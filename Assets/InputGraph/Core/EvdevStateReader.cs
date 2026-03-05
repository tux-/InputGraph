using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class EvdevStateReader : IDisposable
{
	private const int O_RDONLY = 0;

	private const int KEY_MAX = 0x2ff;
	private const int ABS_MAX = 0x3f;
	private const int SW_MAX  = 0x0f;

	private const int IOC_READ = 2;
	private int fd = -1;

	public class DeviceState
	{
		public Dictionary<int, int> keys = new();
		public Dictionary<int, int> abs = new();
		public Dictionary<int, int> switches = new();
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct input_absinfo
	{
		public int value;
		public int minimum;
		public int maximum;
		public int fuzz;
		public int flat;
		public int resolution;
	}

	public EvdevStateReader (string devicePath)
	{
		fd = open(devicePath, O_RDONLY);
		if (fd < 0) {
			throw new Exception("Failed to open device");
		}
	}

	public DeviceState ReadCurrentState ()
	{
		DeviceState state = new DeviceState();

		ReadKeys(state);
		ReadSwitches(state);
		ReadAbsoluteAxes(state);

		return state;
	}

	public void Dispose ()
	{
		if (fd >= 0) {
			close(fd);
			fd = -1;
		}
	}

	private void ReadKeys (DeviceState state)
	{
		byte[] keyBits = new byte[(KEY_MAX + 7) / 8];

		int request = EVIOCGKEY(keyBits.Length);
		ioctl(fd, request, keyBits);

		for (int code = 0; code <= KEY_MAX; code++) {
			if ((keyBits[code / 8] & (1 << (code % 8))) != 0) {
				state.keys[code] = 1;
			}
		}
	}

	private void ReadSwitches (DeviceState state)
	{
		byte[] swBits = new byte[(SW_MAX + 7) / 8];

		int request = EVIOCGSW(swBits.Length);
		ioctl(fd, request, swBits);

		for (int code = 0; code <= SW_MAX; code++) {
			if ((swBits[code / 8] & (1 << (code % 8))) != 0) {
				state.switches[code] = 1;
			}
		}
	}

	private void ReadAbsoluteAxes (DeviceState state)
	{
		for (int abs = 0; abs <= ABS_MAX; abs++) {
			input_absinfo absinfo = new input_absinfo();
			int request = EVIOCGABS(abs);

			if (ioctl(fd, request, ref absinfo) >= 0) {
				state.abs[abs] = absinfo.value;
			}
		}
	}

	private static int IOC (int dir, int type, int nr, int size)
	{
		return (dir << 30) | (type << 8) | (nr) | (size << 16);
	}

	private static int EVIOCGKEY (int len)
	{
		return IOC(IOC_READ, 'E', 0x18, len);
	}

	private static int EVIOCGSW (int len)
	{
		return IOC(IOC_READ, 'E', 0x1b, len);
	}

	private static int EVIOCGABS (int abs)
	{
		return IOC(IOC_READ, 'E', 0x40 + abs, Marshal.SizeOf<input_absinfo>());
	}

	[DllImport("libc", SetLastError = true)]
	private static extern int open(string path, int flags);

	[DllImport("libc", SetLastError = true)]
	private static extern int ioctl(int fd, int request, byte[] data);

	[DllImport("libc", SetLastError = true)]
	private static extern int ioctl(int fd, int request, ref input_absinfo data);

	[DllImport("libc", SetLastError = true)]
	private static extern int close(int fd);
}
