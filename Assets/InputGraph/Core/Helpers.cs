using System;
using System.Collections.Generic;

public static class Presets
{
	public static List<string> ignored {get; private set;} = new List<string>()
	{
		"0000:0000", // PC
		"0000:0001", // Power Button
	};
}

public class InputDeviceInfo
{
	public string devNode;
	public string name;
	public string vendorId;
	public string productId;
	public List<DeviceControl> controls = new();

	public override string ToString ()
	{
		return $"{name} ({vendorId}:{productId}) @ {devNode}";
	}
}

public class ExtendedDeviceInfo
{
	public string manufacturer;
	public string product;
	public string serial;
	public string bus;
	public string physicalPath;

	public override string ToString ()
	{
		return $"{manufacturer} : {product} \"{serial}\" \"{bus}\" \"{physicalPath}\"";
	}
}

public class InputEventArgs : EventArgs
{
	public ushort type;
	public ushort code;
	public int value;
}

public class DeviceControl
{
	public EvdevInputType type;
	public int code;
	public string name;
	public int min;
	public int max;
	public int fuzz; // Used to filter noise (if the change is less than fuzz, ignore it).
	public int flat; // The "dead zone" around the center.
	public int resolution; // The number of units per millimeter (or radian).

	public override string ToString()
	{
		if (type == EvdevInputType.AbsoluteAxis) {
			return $"{type} {name} (Code {code}) [{min}..{max}] {fuzz}";
		}
		return $"{type} {name} (Code {code})";
	}
}

public class EvdevControl
{
	public EvdevEventType type;
	public int code;
}

public class EvdevCapabilities
{
	public bool hasAbs;
	public bool hasRel;
	public bool hasKey;
	public bool hasButtons;
	public bool isKeyboard;
	public bool isMouse;
	public bool isGamepad;

	public bool hasany ()
	{
		return hasAbs || hasRel || hasKey || hasButtons || isKeyboard || isMouse || isGamepad;
	}

	public bool trackit ()
	{
		if (hasAbs) {
			return true;
		}
		if (hasRel) {
			return true;
		}
		if (isGamepad) {
			return true;
		}
		return false;
	}

	public override string ToString ()
	{
		return $"Abs: {hasAbs}, Rel: {hasRel}, Key: {hasKey}, Btn: {hasButtons}, Kbd: {isKeyboard}, Mouse: {isMouse}, Gamepad: {isGamepad}";
	}
}

public class CKeyMetadata
{
	public int code { get; set; }
	public string name { get; set; }
	public string comment { get; set; }
}


public enum EvdevInputType
{
	Button,
	AbsoluteAxis,
	RelativeAxis,
	Unknown
}

public enum EvdevEventType : ushort
{
	EV_SYN = 0x00,
	EV_KEY = 0x01,
	EV_REL = 0x02,
	EV_ABS = 0x03,
	EV_MSC = 0x04,
	EV_SW = 0x05,
	EV_LED = 0x11,
	EV_SND = 0x12,
	EV_REP = 0x14,
	EV_FF = 0x15,
	EV_PWR = 0x16,
	EV_FF_STATUS = 0x17,
	EV_MAX = 0x1f
}
