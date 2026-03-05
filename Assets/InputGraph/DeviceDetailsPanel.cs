using TMPro;
using UnityEngine;

public class DeviceDetailsPanel : MonoBehaviour
{
	[SerializeField]private TMP_InputField idText;
	[SerializeField]private TMP_InputField pathText;

	public void SetActive (InputDevice device)
	{
		gameObject.SetActive(true);
		idText.text = device.info.vendorId + ":" + device.info.productId;
		pathText.text = device.info.devNode;
	}
}
