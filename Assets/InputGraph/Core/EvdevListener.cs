using System;
using System.Runtime.InteropServices;
using System.Threading;

public class EvdevListener : IDisposable
{
	public event EventHandler<InputEventArgs> OnInputEvent;

	private Thread thread;
	private string devicePath;
	private bool running;

	public EvdevListener (string devNode)
	{
		devicePath = devNode;
	}

	public void Start ()
	{
		if (running) {
			throw new Exception("Already running");
		}
		running = true;
		thread = new Thread(ListenLoop);
		thread.IsBackground = true;
		thread.Start();
	}

	public void Stop ()
	{
		running = false;

		if (thread != null && thread.IsAlive) {
			thread.Join();
		}
	}

	private void ListenLoop ()
	{
		int fd = open(devicePath, 0);
		if (fd < 0) {
			Console.WriteLine($"Failed to open {devicePath}");
			return;
		}

		try {
			var evt = new input_event();
			int size = Marshal.SizeOf<input_event>();
			byte[] buffer = new byte[size];

			while (running) {
				int bytes = read(fd, buffer, size);
				if (bytes != size) {
					continue;
				}

				evt = FromBytes(buffer);

				OnInputEvent?.Invoke(this, new InputEventArgs {
					type = evt.type,
					code = evt.code,
					value = evt.value
				});
			}
		}
		finally {
			close(fd);
		}
	}

	public void Dispose ()
	{
		Stop();
	}

	private input_event FromBytes (byte[] data)
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		var evt = Marshal.PtrToStructure<input_event>(handle.AddrOfPinnedObject());
		handle.Free();
		return evt;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct timeval
	{
		public long tv_sec;
		public long tv_usec;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct input_event
	{
		public timeval time;
		public ushort type;
		public ushort code;
		public int value;
	}

	[DllImport("libc")]
	private static extern int open(string path, int flags);

	[DllImport("libc")]
	private static extern int close(int fd);

	[DllImport("libc")]
	private static extern int read(int fd, byte[] buffer, int count);
}
