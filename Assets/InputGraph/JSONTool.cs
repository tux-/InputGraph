using UnityEngine;
using System.Reflection;
using System.Collections;
using SimpleJSON;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;

public static class JSONTool
{
	public static string Serialize (object obj, bool pretty = false)
	{
		if (obj == null) {
			return null;
		}

		JSONObject jsonObject = new JSONObject();

		Type type = obj.GetType();
		foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance)) {
			jsonObject[field.Name] = SerializeValue(field.GetValue(obj));
		}

		foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
			if (property.CanRead) {
				jsonObject[property.Name] = SerializeValue(property.GetValue(obj));
			}
		}

		if (pretty) {
			return Pretty(jsonObject);
		}
		return jsonObject.ToString();
	}

	public static T Deserialize<T> (string jsonString) where T : new()
	{
		if (string.IsNullOrEmpty(jsonString)) {
			return default;
		}

		JSONNode jsonNode = JSON.Parse(jsonString);
		T obj = new T();

		Type type = typeof(T);
		foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance)) {
			if (jsonNode.HasKey(field.Name)) {
				field.SetValue(obj, DeserializeValue(jsonNode[field.Name], field.FieldType));
			}
		}

		foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
			if (property.CanWrite && jsonNode.HasKey(property.Name)) {
				property.SetValue(obj, DeserializeValue(jsonNode[property.Name], property.PropertyType));
			}
		}

		return obj;
	}

	public static string Pretty (JSONNode node, int level = 0)
	{
		var indent = new string('\t', level);
		string result = "";

		if (node.IsObject){
			result += "{\n";
			foreach (var keyValuePair in node.AsObject) {
				result += $"{indent}\t\"{keyValuePair.Key}\": ";
				result += Pretty(keyValuePair.Value, level + 1) + ",\n";
			}
			if (result.EndsWith(",\n")) {
				result = result.Remove(result.Length - 2) + "\n";
			}
			result += $"{indent}}}";
		}
		else if (node.IsArray) {
			result += "[\n";
			foreach (var item in node.AsArray) {
				result += $"{indent}\t{Pretty(item, level + 1)},\n";
			}
			if (result.EndsWith(",\n")) {
				result = result.Remove(result.Length - 2) + "\n";
			}
			result += $"{indent}]";
		}
		else {
			if (node.IsString) {
				result += $"\"{node.Value}\"";
			}
			else if (node.IsNumber) {
				result += System.Text.RegularExpressions.Regex.Replace(node.Value, @"\d+\.\d+", match => {
					float number = float.Parse(match.Value);
					return number.ToString("G");
				});
			}
			else {
				result += node.Value;
			}
		}

		return result;
	}

	public static string Compact (JSONNode node, int level = 0)
	{
		string result = "";

		if (node.IsObject){
			result += "{";
			foreach (var keyValuePair in node.AsObject) {
				result += $"\"{keyValuePair.Key}\": ";
				result += Compact(keyValuePair.Value, level + 1) + ",";
			}
			if (result.EndsWith(",")) {
				result = result.Remove(result.Length - 1);
			}
			result += $"}}";
		}
		else if (node.IsArray) {
			result += "[";
			foreach (var item in node.AsArray) {
				result += $"{Compact(item, level + 1)},";
			}
			if (result.EndsWith(",")) {
				result = result.Remove(result.Length - 1);
			}
			result += $"]";
		}
		else {
			if (node.IsString) {
				result += $"\"{node.Value}\"";
			}
			else if (node.IsNumber) {
				result += System.Text.RegularExpressions.Regex.Replace(node.Value, @"\d+\.\d+", match => {
					float number = float.Parse(match.Value);
					return number.ToString("G");
				});
			}
			else {
				result += node.Value;
			}
		}

		return result;
	}

	private static JSONNode SerializeValue (object value)
	{
		if (value == null) {
			return JSONNull.CreateOrGet();
		}

		Type type = value.GetType();

		if (type == typeof(Vector3)) {
			Vector3 vec = (Vector3) value;
			JSONObject jsonObject = new JSONObject();
			jsonObject["x"] = vec.x;
			jsonObject["y"] = vec.y;
			jsonObject["z"] = vec.z;
			return jsonObject;
		}
		if (type == typeof(Vector3Int)) {
			Vector3Int vec = (Vector3Int) value;
			JSONObject jsonObject = new JSONObject();
			jsonObject["x"] = vec.x;
			jsonObject["y"] = vec.y;
			jsonObject["z"] = vec.z;
			return jsonObject;
		}

		if (type.IsNumeric()) {
			return float.Parse(value.ToString());
		}
		if (type == typeof(bool)) {
			return (bool) value;
		}
		if (type == typeof(string) || type.IsPrimitive) {
			return value.ToString();
		}
		else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>)) {
			JSONObject dictObject = new JSONObject();
			foreach (var entry in (IDictionary) value) {
				var key = entry.GetType().GetProperty("Key").GetValue(entry, null);
				var val = entry.GetType().GetProperty("Value").GetValue(entry, null);
				dictObject[key.ToString()] = SerializeValue(val);
			}
			return dictObject;
		}
		else if (type.IsArray || typeof(IEnumerable).IsAssignableFrom(type)) {
			JSONArray jsonArray = new JSONArray();
			foreach (var item in (IEnumerable)value) {
				jsonArray.Add(SerializeValue(item));
			}
			return jsonArray;
		}
		else {
			return JSON.Parse(Serialize(value));
		}
	}

	private static object DeserializeValue (JSONNode node, Type targetType)
	{
		if (targetType == typeof(string)) {
			return node.Value;
		}
		else if (targetType.IsPrimitive) {
			return Convert.ChangeType(node.Value, targetType);
		}
		else if (targetType == typeof(Vector3)) {
			float x = node["x"].AsFloat;
			float y = node["y"].AsFloat;
			float z = node["z"].AsFloat;
			return new Vector3(x, y, z);
		}
		else if (targetType == typeof(Vector3Int)) {
			int x = node["x"].AsInt;
			int y = node["y"].AsInt;
			int z = node["z"].AsInt;
			return new Vector3Int(x, y, z);
		}
		else if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Dictionary<,>)) {
			Type keyType = targetType.GetGenericArguments()[0];
			Type valueType = targetType.GetGenericArguments()[1];
			IDictionary dict = (IDictionary)Activator.CreateInstance(targetType);
			JSONObject dictObject = node.AsObject;

			foreach (var keyValuePair in dictObject) {
				object key = Convert.ChangeType(keyValuePair.Key, keyType);
				object value = DeserializeValue(keyValuePair.Value, valueType);
				dict.Add(key, value);
			}

			return dict;
		}
		else if (targetType.IsArray) {
			Type elementType = targetType.GetElementType();
			JSONArray jsonArray = node.AsArray;
			Array array = Array.CreateInstance(elementType, jsonArray.Count);

			for (int i = 0; i < jsonArray.Count; i++) {
				array.SetValue(DeserializeValue(jsonArray[i], elementType), i);
			}
			return array;
		}
		else if (typeof(IEnumerable).IsAssignableFrom(targetType)) {
			Type itemType = targetType.GenericTypeArguments[0];
			IList list = (IList) Activator.CreateInstance(typeof(List<>).MakeGenericType(itemType));

			foreach (var item in node.AsArray) {
				list.Add(DeserializeValue(item, itemType));
			}
			return list;
		}
		else {
			MethodInfo method = typeof(JSONTool).GetMethod(nameof(Deserialize), BindingFlags.Static | BindingFlags.Public);
			MethodInfo genericMethod = method.MakeGenericMethod(targetType);
			return genericMethod.Invoke(null, new object[] {
				node.ToString()
			});
		}
	}
}
