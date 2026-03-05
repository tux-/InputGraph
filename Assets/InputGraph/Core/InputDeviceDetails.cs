using System;
using System.Runtime.InteropServices;

public static class InputDeviceDetails
{
	public static ExtendedDeviceInfo Query (InputDeviceInfo device)
	{
		var udev = udev_new();

		var dev = udev_device_new_from_subsystem_sysname(
			udev,
			"input",
			device.devNode.Substring(device.devNode.LastIndexOf('/') + 1)
		);

		if (dev == IntPtr.Zero) {
			return null;
		}

		var parent = udev_device_get_parent_with_subsystem_devtype(dev, "usb", "usb_device");
		if (parent == IntPtr.Zero) {
			parent = udev_device_get_parent_with_subsystem_devtype(dev, "hid", null);
		}

		var info = new ExtendedDeviceInfo
		{
			manufacturer = GetProp(parent, "ID_VENDOR_FROM_DATABASE"),
			product = GetProp(parent, "ID_MODEL_FROM_DATABASE"),
			serial = GetProp(parent, "ID_SERIAL_SHORT"),
			bus = GetProp(dev, "ID_BUS"),
			physicalPath = PtrToString(udev_device_get_syspath(dev))
		};

		udev_device_unref(dev);
		udev_unref(udev);

		return info;
	}

	private static string GetProp (IntPtr dev, string key)
	{
		if (dev == IntPtr.Zero) {
			return null;
		}

		return PtrToString(udev_device_get_property_value(dev, key));
	}

	private static string PtrToString (IntPtr ptr)
	{
		return ptr == IntPtr.Zero ? null : Marshal.PtrToStringAnsi(ptr);
	}

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_new();

	[DllImport("libudev.so.1")]
	private static extern void udev_unref(IntPtr udev);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_new_from_subsystem_sysname(
		IntPtr udev,
		string subsystem,
		string sysname);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_parent_with_subsystem_devtype(
		IntPtr dev,
		string subsystem,
		string devtype);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_property_value(IntPtr dev, string key);

	[DllImport("libudev.so.1")]
	private static extern IntPtr udev_device_get_syspath(IntPtr dev);

	[DllImport("libudev.so.1")]
	private static extern void udev_device_unref(IntPtr dev);
}
