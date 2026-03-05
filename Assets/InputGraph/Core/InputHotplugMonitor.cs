using System;
using System.Runtime.InteropServices;
using System.Threading;

public class InputHotplugMonitor : IDisposable
{
	public event Action<InputDeviceInfo> DeviceAdded;
	public event Action<InputDeviceInfo> DeviceRemoved;

	private Thread thread;
	private bool running;

	public void Start ()
	{
		running = true;
		thread = new Thread(MonitorLoop);
		thread.IsBackground = true;
		thread.Start();
	}

	public void Stop ()
	{
		running = false;
	}

	public void Dispose ()
	{
		Stop();
	}

	private void MonitorLoop ()
	{
		var udev = udev_new();
		var monitor = udev_monitor_new_from_netlink(udev, "udev");

		udev_monitor_enable_receiving(monitor);

		int fd = udev_monitor_get_fd(monitor);

		while (running) {
			if (poll(fd, 500)) {
				var dev = udev_monitor_receive_device(monitor);
				if (dev == IntPtr.Zero) {
					continue;
				}

				string action = PtrToString(udev_device_get_action(dev));
				string node = PtrToString(udev_device_get_devnode(dev));

				if (node == null) {
					var parent = udev_device_get_parent_with_subsystem_devtype(dev, "input", null);
					if (parent != IntPtr.Zero) {
						node = PtrToString(udev_device_get_devnode(parent));
					}
				}

				if (!string.IsNullOrEmpty(node) && node.Contains("/event")) {
					var info = new InputDeviceInfo
					{
						devNode = node,
						vendorId = PtrToString(udev_device_get_property_value(dev, "ID_VENDOR_ID")),
						productId = PtrToString(udev_device_get_property_value(dev, "ID_MODEL_ID"))
					};

					if (action == "add") {
						UnityMainThreadDispatcher.instance.Enqueue(() => {
							DeviceAdded?.Invoke(info);
						});
					}
					else if (action == "remove") {
						UnityMainThreadDispatcher.instance.Enqueue(() => {
							DeviceRemoved?.Invoke(info);
						});
					}
				}

				udev_device_unref(dev);
			}
		}

		udev_monitor_unref(monitor);
		udev_unref(udev);
	}


	private static bool poll (int fd, int timeoutMs)
	{
		pollfd pfd = new pollfd { fd = fd, events = 1 };
		return poll(ref pfd, 1, timeoutMs) > 0;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct pollfd
	{
		public int fd;
		public short events;
		public short revents;
	}

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_parent_with_subsystem_devtype(IntPtr dev, string subsystem, string devtype);

	[DllImport("libc")]
	private static extern int poll(ref pollfd fds, uint nfds, int timeout);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_new();

	[DllImport("libudev.so.1")]
	private static extern void udev_unref(IntPtr udev);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_monitor_new_from_netlink(IntPtr udev, string name);

	[DllImport("libudev.so.1")]
	private static extern void udev_monitor_unref(IntPtr monitor);

	[DllImport("libudev.so.1")]
	private static extern int udev_monitor_enable_receiving(IntPtr monitor);

	[DllImport("libudev.so.1")]
	private static extern int udev_monitor_get_fd(IntPtr monitor);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_monitor_receive_device(IntPtr monitor);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_action(IntPtr dev);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_devnode(IntPtr dev);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_property_value(IntPtr dev, string key);

	[DllImport("libudev.so.1")]
	private static extern void udev_device_unref(IntPtr dev);

	private static string PtrToString (IntPtr ptr)
	{
		return ptr == IntPtr.Zero ? null : Marshal.PtrToStringAnsi(ptr);
	}
}
