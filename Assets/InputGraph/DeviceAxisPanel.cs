using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeviceAxisPanel : MonoBehaviour
{
	[SerializeField]private TMP_InputField titleInput;
	[SerializeField]private TMP_Text codeText;
	[SerializeField]private TMP_Text axisTypeText;

	[SerializeField]private Transform xPanel;
	[SerializeField]private TMP_Text xIdText;
	[SerializeField]private TMP_InputField xMinText;
	[SerializeField]private TMP_InputField xMaxText;
	[SerializeField]private TMP_Text xNowText;
	[SerializeField]private TMP_Text xSysMinText;
	[SerializeField]private TMP_Text xSysMaxText;
	[SerializeField]private TMP_Text xSysFuzzText;
	[SerializeField]private TMP_Text xSysFlatText;
	[SerializeField]private TMP_Text xSysResolutionText;

	[SerializeField]private Transform yPanel;
	[SerializeField]private TMP_Text yIdText;
	[SerializeField]private TMP_InputField yMinText;
	[SerializeField]private TMP_InputField yMaxText;
	[SerializeField]private TMP_Text yNowText;
	[SerializeField]private TMP_Text ySysMinText;
	[SerializeField]private TMP_Text ySysMaxText;
	[SerializeField]private TMP_Text ySysFuzzText;
	[SerializeField]private TMP_Text ySysFlatText;
	[SerializeField]private TMP_Text ySysResolutionText;

	[SerializeField]private Transform zPanel;
	[SerializeField]private TMP_Text zIdText;
	[SerializeField]private TMP_InputField zMinText;
	[SerializeField]private TMP_InputField zMaxText;
	[SerializeField]private TMP_Text zNowText;
	[SerializeField]private TMP_Text zSysMinText;
	[SerializeField]private TMP_Text zSysMaxText;
	[SerializeField]private TMP_Text zSysFuzzText;
	[SerializeField]private TMP_Text zSysFlatText;
	[SerializeField]private TMP_Text zSysResolutionText;

	private InputDevice device;
	private string id;
	private bool isAbsolute;
	private bool dirty = false;

	public void SetActive (InputDevice device, string id, bool isAbsolute)
	{
		gameObject.SetActive(true);
		xPanel.gameObject.SetActive(false);
		yPanel.gameObject.SetActive(false);
		zPanel.gameObject.SetActive(false);

		titleInput.text = "";
		codeText.text = id;
		if (isAbsolute) {
			axisTypeText.text = "Absolute";
			DeviceDataAxis d = device.data.abs[id];
			if (d.x != null) {
				xPanel.gameObject.SetActive(true);
				xIdText.text = "" + d.x.id;
				xSysMinText.text = "" + d.x.sys.min;
				xSysMaxText.text = "" + d.x.sys.max;
				xSysFuzzText.text = "Fuzz: " + d.x.sys.fuzz;
				xSysFlatText.text = "Flat: " + d.x.sys.flat;
				xSysResolutionText.text = "Res: " + d.x.sys.resolution;
			}
			if (d.y != null) {
				yPanel.gameObject.SetActive(true);
				yIdText.text = "" + d.y.id;
				ySysMinText.text = "" + d.y.sys.min;
				ySysMaxText.text = "" + d.y.sys.max;
				ySysFuzzText.text = "Fuzz: " + d.y.sys.fuzz;
				ySysFlatText.text = "Flat: " + d.y.sys.flat;
				ySysResolutionText.text = "Res: " + d.y.sys.resolution;
			}
			if (d.z != null) {
				zPanel.gameObject.SetActive(true);
				zIdText.text = "" + d.z.id;
				zSysMinText.text = "" + d.z.sys.min;
				zSysMaxText.text = "" + d.z.sys.max;
				zSysFuzzText.text = "Fuzz: " + d.z.sys.fuzz;
				zSysFlatText.text = "Flat: " + d.z.sys.flat;
				zSysResolutionText.text = "Res: " + d.z.sys.resolution;
			}
		}
		else {
			axisTypeText.text = "Relative";
			DeviceDataAxis d = device.data.rel[id];
			if (d.x != null) {
				xPanel.gameObject.SetActive(true);
				xIdText.text = "" + d.x.id;
			}
			if (d.y != null) {
				yPanel.gameObject.SetActive(true);
				yIdText.text = "" + d.y.id;
			}
			if (d.z != null) {
				zPanel.gameObject.SetActive(true);
				zIdText.text = "" + d.z.id;
			}
		}

		this.device = device;
		this.id = id;
		this.isAbsolute = isAbsolute;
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

		if (isAbsolute) {
			DeviceDataAxis d = device.data.abs[id];
			if (d.x != null) {
				xMinText.text = "" + d.x.min;
				xMaxText.text = "" + d.x.max;
				xNowText.text = "" + d.x.value;
			}
			if (d.y != null) {
				yMinText.text = "" + d.y.min;
				yMaxText.text = "" + d.y.max;
				yNowText.text = "" + d.y.value;
			}
			if (d.z != null) {
				zMinText.text = "" + d.z.min;
				zMaxText.text = "" + d.z.max;
				zNowText.text = "" + d.z.value;
			}
		}
		else {
			DeviceDataAxis d = device.data.rel[id];
			if (d.x != null) {
				xMinText.text = "" + d.x.min;
				xMaxText.text = "" + d.x.max;
				xNowText.text = "" + d.x.value;
			}
			if (d.y != null) {
				yMinText.text = "" + d.y.min;
				yMaxText.text = "" + d.y.max;
				yNowText.text = "" + d.y.value;
			}
			if (d.z != null) {
				zMinText.text = "" + d.z.min;
				zMaxText.text = "" + d.z.max;
				zNowText.text = "" + d.z.value;
			}
		}
	}
}
