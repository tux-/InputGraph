using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public static class CHeaderScanner
{
	public static List<CKeyMetadata> FetchKeysWithComments ()
	{
		var keyList = new List<CKeyMetadata>();
		string path = "/usr/include/linux/input-event-codes.h";

		if (!File.Exists(path)) {
			Console.WriteLine("Header file not found.");
			return keyList;
		}

		var regex = new Regex(@"#define\s+(KEY_[A-Z0-9_]+)\s+(0x[0-9a-fA-F]+|[0-9]+)(?:\s*\/\*\s*(.*)\s*\*\/)?");

		foreach (var line in File.ReadAllLines(path)) {
			var match = regex.Match(line);
			if (match.Success) {
				string name = match.Groups[1].Value;
				string rawValue = match.Groups[2].Value;
				string comment = match.Groups[3].Value.Trim();

				int code = rawValue.StartsWith("0x") ? Convert.ToInt32(rawValue, 16) : int.Parse(rawValue);

				keyList.Add(new CKeyMetadata {
					code = code,
					name = name,
					comment = string.IsNullOrEmpty(comment) ? null : comment
				});
			}
		}
		return keyList;
	}

	public static List<CKeyMetadata> FetchAxisWithComments ()
	{
		var keyList = new List<CKeyMetadata>();
		string path = "/usr/include/linux/input-event-codes.h";

		if (!File.Exists(path)) {
			Console.WriteLine("Header file not found.");
			return keyList;
		}

		var regex = new Regex(@"#define\s+(ABS_[A-Z0-9_]+)\s+(0x[0-9a-fA-F]+|[0-9]+)(?:\s*\/\*\s*(.*)\s*\*\/)?");

		foreach (var line in File.ReadAllLines(path)) {
			var match = regex.Match(line);
			if (match.Success) {
				string name = match.Groups[1].Value;
				string rawValue = match.Groups[2].Value;
				string comment = match.Groups[3].Value.Trim();

				int code = rawValue.StartsWith("0x") ? Convert.ToInt32(rawValue, 16) : int.Parse(rawValue);

				keyList.Add(new CKeyMetadata {
					code = code,
					name = name,
					comment = string.IsNullOrEmpty(comment) ? null : comment
				});
			}
		}
		return keyList;
	}

	public static List<CKeyMetadata> FetchRelativeWithComments ()
	{
		var keyList = new List<CKeyMetadata>();
		string path = "/usr/include/linux/input-event-codes.h";

		if (!File.Exists(path)) {
			Console.WriteLine("Header file not found.");
			return keyList;
		}

		var regex = new Regex(@"#define\s+(REL_[A-Z0-9_]+)\s+(0x[0-9a-fA-F]+|[0-9]+)(?:\s*\/\*\s*(.*)\s*\*\/)?");

		foreach (var line in File.ReadAllLines(path)) {
			var match = regex.Match(line);
			if (match.Success) {
				string name = match.Groups[1].Value;
				string rawValue = match.Groups[2].Value;
				string comment = match.Groups[3].Value.Trim();

				int code = rawValue.StartsWith("0x") ? Convert.ToInt32(rawValue, 16) : int.Parse(rawValue);

				keyList.Add(new CKeyMetadata {
					code = code,
					name = name,
					comment = string.IsNullOrEmpty(comment) ? null : comment
				});
			}
		}
		return keyList;
	}
}
