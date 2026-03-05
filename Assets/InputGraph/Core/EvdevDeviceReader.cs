using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

public static class EvdevDeviceReader
{
	private const int EV_KEY = 0x01;
	private const int EV_ABS = 0x03;

	private const int EV_REL = 0x02;
	private const int BTN_MOUSE_LEFT = 0x110;

	private const int KEY_A = 30;
	private const int KEY_Z = 44;

	private const int BTN_GAMEPAD = 0x130;
	private const int BTN_SOUTH = 0x130;
	private const int BTN_EAST = 0x131;
	private const int BTN_NORTH = 0x133;
	private const int BTN_WEST = 0x134;
	private const int BTN_JOYSTICK = 0x120;

	private const int IOC_READ = 2;

	public static List<InputDeviceInfo> Scan ()
	{
		var devices = new List<InputDeviceInfo>();

		foreach (var path in Directory.GetFiles("/dev/input", "event*")) {
			int fd = open(path, 0);

			if (fd < 0) {
				continue;
			}

			try {
				string name = GetName(fd);
				var ids = GetIds(fd);

				devices.Add(new InputDeviceInfo
				{
					devNode = path,
					name = name,
					vendorId = ids.vendor.ToLower(),
					productId = ids.product.ToLower()
				});
			}
			finally {
				close(fd);
			}
		}

		return devices;
	}

	private static (string vendor, string product) GetIds (int fd)
	{
		input_id id = new input_id();

		if (ioctl(fd, EVIOCGID(), ref id) >= 0) {
			return (
				id.vendor.ToString("X4"),
				id.product.ToString("X4")
			);
		}

		return ("0000", "0000");
	}

	private static string GetName (int fd)
	{
		byte[] buffer = new byte[256];
		if (ioctl(fd, EVIOCGNAME(buffer.Length), buffer) >= 0) {
			return System.Text.Encoding.ASCII.GetString(buffer).TrimEnd('\0');
		}

		return "Unknown";
	}

	public static void SetDeviceInfoControls (InputDeviceInfo info)
	{
		int fd = open(info.devNode, 0);
		if (fd < 0) {
			return;
		}

		try {
			byte[] keyBits = new byte[512];
			ioctl(fd, EVIOCGBIT((int)EvdevEventType.EV_KEY, keyBits.Length), keyBits);
			for (int code = 0; code < keyBits.Length * 8; code++) {
				if (TestBit(keyBits, code)) {
					info.controls.Add(new DeviceControl {
						type = EvdevInputType.Button,
						code = code,
					});
				}
			}

			byte[] absBits = new byte[256];
			ioctl(fd, EVIOCGBIT((int)EvdevEventType.EV_ABS, absBits.Length), absBits);
			for (int code = 0; code < absBits.Length * 8; code++) {
				if (TestBit(absBits, code)) {
					var absInfo = new input_absinfo();
					ioctl(fd, EVIOCGABS(code), ref absInfo);

					info.controls.Add(new DeviceControl {
						type = EvdevInputType.AbsoluteAxis,
						code = code,
						min = absInfo.minimum,
						max = absInfo.maximum,
						fuzz = absInfo.fuzz,
						flat = absInfo.flat,
						resolution = absInfo.resolution,
					});
				}
			}

			byte[] relBits = new byte[256];
			ioctl(fd, EVIOCGBIT((int)EvdevEventType.EV_REL, relBits.Length), relBits);
			for (int code = 0; code < relBits.Length * 8; code++) {
				if (TestBit(relBits, code)) {
					info.controls.Add(new DeviceControl {
						type = EvdevInputType.RelativeAxis,
						code = code,
					});
				}
			}
		}
		finally {
			close(fd);
		}
	}

	public static EvdevCapabilities Probe (string devNode)
	{
		int fd = open(devNode, 0);
		if (fd < 0) {
			return null;
		}

		try {
			var caps = new EvdevCapabilities();

			byte[] evBits = new byte[32];
			ioctl(fd, EVIOCGBIT(0, evBits.Length), evBits);

			caps.hasAbs = TestBit(evBits, EV_ABS);

			caps.hasKey = TestBit(evBits, EV_KEY);
			caps.hasRel = TestBit(evBits, EV_REL);

			byte[] keyBits = new byte[256];
			ioctl(fd, EVIOCGBIT(EV_KEY, keyBits.Length), keyBits);

			bool hasGamepadButtons =
				TestBit(keyBits, BTN_GAMEPAD) ||
				TestBit(keyBits, BTN_SOUTH) ||
				TestBit(keyBits, BTN_EAST) ||
				TestBit(keyBits, BTN_NORTH) ||
				TestBit(keyBits, BTN_WEST) ||
				TestBit(keyBits, BTN_JOYSTICK);

			if (caps.hasKey) {
				caps.hasButtons = HasAnySet(keyBits);
				caps.isKeyboard = TestBit(keyBits, KEY_A) && TestBit(keyBits, KEY_Z);
				caps.isGamepad = caps.hasAbs && hasGamepadButtons;
				caps.isMouse = caps.hasRel && TestBit(keyBits, BTN_MOUSE_LEFT);
			}

			return caps;
		}
		finally {
			close(fd);
		}
	}

	// public static List<EvdevControl> GetAllControls (string devNode)
	// {
	// 	int fd = open(devNode, 0);
	// 	if (fd < 0) {
	// 		return null;
	// 	}

	// 	var controls = new List<EvdevControl>();

	// 	try {
	// 		byte[] evBits = new byte[32];
	// 		ioctl(fd, EVIOCGBIT(0, evBits.Length), evBits);

	// 		for (int evType = 0; evType <= (int)EvdevEventType.EV_MAX; evType++) {
	// 			if (!TestBit(evBits, evType)) {
	// 				continue;
	// 			}

	// 			int maxBits = evType == (int)EvdevEventType.EV_KEY ? 512 : 256;
	// 			byte[] bits = new byte[maxBits];
	// 			ioctl(fd, EVIOCGBIT(evType, bits.Length), bits);

	// 			for (int code = 0; code < maxBits * 8; code++) {
	// 				if (TestBit(bits, code)) {
	// 					controls.Add(new EvdevControl {
	// 						Type = (EvdevEventType)evType,
	// 						Code = code
	// 					});
	// 				}
	// 			}
	// 		}

	// 		return controls;
	// 	}
	// 	finally {
	// 		close(fd);
	// 	}
	// }

	private static string GetDeviceName (int fd)
	{
		byte[] buffer = new byte[256];
		if (ioctl(fd, EVIOCGNAME(buffer.Length), buffer) >= 0) {
			return System.Text.Encoding.ASCII.GetString(buffer).TrimEnd('\0');
		}
		return "Unknown";
	}

	// static string GetPhysicalPath(int fd)
	// {
	// 	byte[] buffer = new byte[256];
	// 	if (ioctl(fd, EVIOCGPHYS(buffer.Length), buffer) >= 0)
	// 		return System.Text.Encoding.ASCII.GetString(buffer).TrimEnd('\0');
	// 	return "Unknown";
	// }

	// static string GetSerialNumber(int fd)
	// {
	// 	byte[] buffer = new byte[256];
	// 	if (ioctl(fd, EVIOCGUNIQ(buffer.Length), buffer) >= 0)
	// 		return System.Text.Encoding.ASCII.GetString(buffer).TrimEnd('\0');
	// 	return "Unknown";
	// }



	private static bool HasAnySet (byte[] bits)
	{
		foreach (var b in bits) {
			if (b != 0) {
				return true;
			}
		}
		return false;
	}

	private static (string vendor, string product) GetDeviceIds (int fd)
	{
		input_id id = new input_id();
		if (ioctl(fd, EVIOCGID(), ref id) >= 0) {
			return (id.vendor.ToString("X4"), id.product.ToString("X4"));
		}
		return ("0000", "0000");
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct input_id
	{
		public ushort bustype;
		public ushort vendor;
		public ushort product;
		public ushort version;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct input_absinfo
	{
		public int minimum;
		public int maximum;
		public int fuzz;
		public int flat;
		public int resolution;
	}

	private static bool TestBit (byte[] array, int bit)
	{
		int index = bit / 8;
		int offset = bit % 8;

		if (index >= array.Length) {
			return false;
		}

		return (array[index] & (1 << offset)) != 0;
	}

	private static int EVIOCGABS (int code)
	{
		return IOC(IOC_READ, 'E', 0x40 + code, Marshal.SizeOf<input_absinfo>());
	}

	private static int EVIOCGNAME (int len)
	{
		return IOC(IOC_READ, 'E', 0x06, len);
	}

	private static int EVIOCGID ()
	{
		return IOC(IOC_READ, 'E', 0x02, Marshal.SizeOf<input_id>());
	}

	private static int EVIOCGBIT (int ev, int len)
	{
		return IOC(IOC_READ, 'E', 0x20 + ev, len);
	}

	private static int IOC (int dir, char type, int nr, int size)
	{
		return (dir << 30) | (type << 8) | (nr << 0) | (size << 16);
	}

	[DllImport("libc")]
	private static extern int open(string path, int flags);

	[DllImport("libc")]
	private static extern int close(int fd);

	[DllImport("libc")]
	private static extern int ioctl(int fd, int request, byte[] data);

	[DllImport("libc")]
	private static extern int ioctl(int fd, int request, ref input_absinfo data);

	[DllImport("libc")]
	private static extern int ioctl(int fd, int request, ref input_id data);
}
