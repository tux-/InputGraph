using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeviceButtonPanel : MonoBehaviour
{
	[SerializeField]private TMP_InputField titleInput;
	[SerializeField]private TMP_Text codeText;
	[SerializeField]private TMP_Text nameText;

	private bool dirty = false;

	public void SetActive (InputDevice device, int index)
	{
		gameObject.SetActive(true);

		List<CKeyMetadata> meta = CHeaderScanner.FetchKeysWithComments();

		titleInput.text = "";
		codeText.text = "" + index;
		nameText.text = "No Name";
		foreach (CKeyMetadata m in meta) {
			if (m.code == index) {
				nameText.text = m.name;
			}
		}

		SetValue();
	}

	public void SetValue ()
	{
		dirty = true;
	}

	private void Update ()
	{
		if (!dirty) {
			return;
		}
		dirty = false;
	}
}
