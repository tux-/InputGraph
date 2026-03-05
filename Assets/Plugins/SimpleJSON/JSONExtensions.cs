using System.Collections.Generic;
using SimpleJSON;
using UnityEngine;

public static class JSONExtensions
{
	public static void DeepMerge (this JSONNode target, JSONNode source)
	{
		if (target == null || source == null) {
			return;
		}

		foreach (KeyValuePair<string, JSONNode> kvp in source) {
			if (target[kvp.Key].IsObject && kvp.Value.IsObject) {
				target[kvp.Key].DeepMerge(kvp.Value);
			}
			else if (target[kvp.Key] == null) {
				target[kvp.Key] = kvp.Value;
			}
		}
	}

	public static bool Contains (this JSONArray array, string value)
	{
		foreach (JSONNode node in array) {
			if (node.Value == value) {
				return true;
			}
		}
		return false;
	}

	public static bool Contains (this JSONArray array, int value)
	{
		foreach (JSONNode node in array) {
			if (node.AsInt == value) {
				return true;
			}
		}
		return false;
	}

	public static bool Contains (this JSONArray array, float value)
	{
		foreach (JSONNode node in array) {
			if (Mathf.Approximately(node.AsFloat, value)) {
				return true;
			}
		}
		return false;
	}
}
