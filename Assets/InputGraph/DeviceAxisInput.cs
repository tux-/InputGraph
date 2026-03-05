using TMPro;
using UnityEngine;

public class DeviceAxisInput : MonoBehaviour
{
	[field: SerializeField]public TMP_Text title {get; private set;}

	[SerializeField]private Transform axisPixel;
	[SerializeField]private Transform zPixel;

	private InputDevice device;
	private string id;

	public void SetActive (InputDevice device, string id, bool isAbsolute)
	{
		gameObject.SetActive(true);
		this.device = device;
		this.id = id;
	}

	public void Update ()
	{
		if (device == null) {
			return;
		}

		if (device.data.abs.ContainsKey(id)) {
			Vector3 newPos = axisPixel.localPosition;
			DeviceDataAxis idx = device.data.abs[id];

			if ((idx.x != null) && (idx.x.min != idx.x.max)) {
				float newValue = (float)(idx.x.value - idx.x.min) / (float)(idx.x.max - idx.x.min);
				newPos.x = Mathf.Lerp(-85f, 85f, newValue);
			}
			if ((idx.y != null) && (idx.y.min != idx.y.max)) {
				float newValue = (float)(idx.y.value - idx.y.min) / (float)(idx.y.max - idx.y.min);
				newPos.y = Mathf.Lerp(85f, -85f, newValue);
			}
			axisPixel.localPosition = newPos;

			if ((idx.z != null) && (idx.z.min != idx.z.max)) {
				float newValue = (float)(idx.z.value - idx.z.min) / (float)(idx.z.max - idx.z.min);
				newPos = zPixel.localPosition;
				newPos.x = Mathf.Lerp(-85f, 85f, newValue);
				zPixel.localPosition = newPos;
			}
		}
		else if (device.data.rel.ContainsKey(id)) {
			Vector3 newPos = axisPixel.localPosition;
			DeviceDataAxis idx = device.data.rel[id];

			if ((idx.x != null) && (idx.x.min != idx.x.max)) {
				float newValue = (float)(idx.x.value - idx.x.min) / (float)(idx.x.max - idx.x.min);
				newPos.x = Mathf.Lerp(-85f, 85f, newValue);
			}
			if ((idx.y != null) && (idx.y.min != idx.y.max)) {
				float newValue = (float)(idx.y.value - idx.y.min) / (float)(idx.y.max - idx.y.min);
				newPos.y = Mathf.Lerp(85f, -85f, newValue);
			}
			axisPixel.localPosition = newPos;

			if ((idx.z != null) && (idx.z.min != idx.z.max)) {
				float newValue = (float)(idx.z.value - idx.z.min) / (float)(idx.z.max - idx.z.min);
				newPos = zPixel.localPosition;
				newPos.x = Mathf.Lerp(-85f, 85f, newValue);
				zPixel.localPosition = newPos;
			}
		}
	}
}
