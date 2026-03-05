using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum InputType
{
	Button,
	Axis,
	Relative,
}

public class InputDevice
{
	public InputDeviceInfo info;
	public ExtendedDeviceInfo extended;
	public EvdevCapabilities cap;
	public DeviceData data;

	public InputDevice ()
	{
		data = new();
	}

	public void InputEvent (ushort type, ushort code, int value)
	{
		if (type == 1) {
			data.btn[code].state = (value == 0 ? true : false);
		}
		else if (type == 2) {
			var b = data.RelRange(code);
			if (b != null) {
				b.value = value;
				if ((b.min == null) || (value < b.min)) {
					b.min = value;
				}
				if ((b.max == null) || (value > b.max)) {
					b.max = value;
				}
			}
		}
		else if (type == 3) {
			var b = data.AbsRange(code);
			if (b != null) {
				b.value = value;
				if ((b.min == null) || (value < b.min)) {
					b.min = value;
				}
				if ((b.max == null) || (value > b.max)) {
					b.max = value;
				}
			}
		}
	}
}

[Serializable]
public class DeviceDataRange
{
	public int id;
	public int? min = null;
	public int? max = null;
	public int value;
	public bool detected;
	public DeviceControl sys;
}

[Serializable]
public class DeviceDataAxis
{
	public string title;
	public string name;
	public DeviceDataRange x;
	public DeviceDataRange y;
	public DeviceDataRange z;
}

[Serializable]
public class DeviceDataButton
{
	public string title;
	public string name;
	public bool state;
	public bool detected;
}

[Serializable]
public class DeviceData
{
	public int vendorId;
	public int productId;
	public string name;
	public Dictionary<string, DeviceDataAxis> abs;
	public Dictionary<string, DeviceDataAxis> rel;
	public Dictionary<int, DeviceDataButton> btn;

	public string GetButtonName (int id)
	{
		if (!string.IsNullOrEmpty(btn[id].title)) {
			return btn[id].title;
		}
		if (!string.IsNullOrEmpty(btn[id].name)) {
			return btn[id].name;
		}
		return id.ToString();
	}

	public string AbsKey (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in abs) {
			if ((dda.Value.x != null) && (dda.Value.x.id == i)) {
				return dda.Key;
			}
			else if ((dda.Value.y != null) && (dda.Value.y.id == i)) {
				return dda.Key;
			}
			else if ((dda.Value.z != null) && (dda.Value.z.id == i)) {
				return dda.Key;
			}
		}
		return null;
	}
	public DeviceDataAxis AbsAxis (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in abs) {
			if ((dda.Value.x != null) && (dda.Value.x.id == i)) {
				return dda.Value;
			}
			else if ((dda.Value.y != null) && (dda.Value.y.id == i)) {
				return dda.Value;
			}
			else if ((dda.Value.z != null) && (dda.Value.z.id == i)) {
				return dda.Value;
			}
		}
		return null;
	}
	public DeviceDataRange AbsRange (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in abs) {
			if ((dda.Value.x != null) && (dda.Value.x.id == i)) {
				return dda.Value.x;
			}
			else if ((dda.Value.y != null) && (dda.Value.y.id == i)) {
				return dda.Value.y;
			}
			else if ((dda.Value.z != null) && (dda.Value.z.id == i)) {
				return dda.Value.z;
			}
		}
		return null;
	}

	public string RelKey (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in rel) {
			if ((dda.Value.x.id == i) || (dda.Value.y.id == i) || (dda.Value.z.id == i)) {
				return dda.Key;
			}
		}
		return null;
	}
	public DeviceDataAxis RelAxis (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in rel) {
			if ((dda.Value.x.id == i) || (dda.Value.y.id == i) || (dda.Value.z.id == i)) {
				return dda.Value;
			}
		}
		return null;
	}
	public DeviceDataRange RelRange (int i)
	{
		foreach (KeyValuePair<string, DeviceDataAxis> dda in rel) {
			if ((dda.Value.x != null) && (dda.Value.x.id == i)) {
				return dda.Value.x;
			}
			else if ((dda.Value.y != null) && (dda.Value.y.id == i)) {
				return dda.Value.y;
			}
			else if ((dda.Value.z != null) && (dda.Value.z.id == i)) {
				return dda.Value.z;
			}
		}
		return null;
	}

	public DeviceData ()
	{
		abs = new();
		rel = new();
		btn = new();
	}
}

public class GameManager : SingleBehaviour<GameManager>
{
	[SerializeField]private Transform scrollPanel;
	[SerializeField]private DeviceButton buttonPrefab;
	[SerializeField]private Transform buttonsPanel;
	[SerializeField]private DeviceButtonInput buttonInputPrefab;
	[SerializeField]private Transform axisPanel;
	[SerializeField]private DeviceAxisInput axisInputPrefab;
	[SerializeField]private Color green;
	[SerializeField]private Color red;

	[field: SerializeField]public DeviceDetailsPanel deviceDetailsPanel {get; private set;}
	[field: SerializeField]public DeviceAxisPanel deviceAxisPanel {get; private set;}
	[field: SerializeField]public DeviceButtonPanel deviceButtonPanel {get; private set;}

	[field: SerializeField]public Color ui1 {get; private set;}
	[field: SerializeField]public Color ui2 {get; private set;}
	[field: SerializeField]public Color ui3 {get; private set;}
	[field: SerializeField]public Color ui4 {get; private set;}
	[field: SerializeField]public Color ui5 {get; private set;}
	[field: SerializeField]public Color ui6 {get; private set;}
	[field: SerializeField]public Color ui7 {get; private set;}
	[field: SerializeField]public Color ui8 {get; private set;}
	[field: SerializeField]public Color ui9 {get; private set;}

	[SerializeField]private TMP_Text detailsTitle;
	InputHotplugMonitor monitor;

	private Dictionary<string, InputDevice> inputDevices;

	private List<string> deviceList;
	List<CKeyMetadata> metaKeys;
	List<CKeyMetadata> metaAxis;
	List<CKeyMetadata> metaRelative;

	EvdevManager ev;
	private string activeDevicePath;
	private List<int> activeInputIds;
	private Dictionary<string, Dictionary<int, DeviceButtonInput>> deviceBtnGO;
	private Dictionary<string, Dictionary<int, DeviceAxisInput>> deviceAbsGO;
	private Dictionary<string, Dictionary<int, DeviceAxisInput>> deviceRelGO;

	[SerializeField]private RectTransform deviceInfoTransform;

	private void HideSidepanels ()
	{
		activeDevicePath = null;
		activeInputIds = new();

		deviceDetailsPanel.gameObject.SetActive(false);
		deviceAxisPanel.gameObject.SetActive(false);
		deviceButtonPanel.gameObject.SetActive(false);
	}

	private void SetDeviceData (InputDevice device)
	{
		foreach (DeviceControl control in device.info.controls) {
			if (control.type == EvdevInputType.Button) {
				DeviceDataButton ddb = new DeviceDataButton();

				foreach (CKeyMetadata m in metaKeys) {
					if (m.code == control.code) {
						ddb.name = m.name;
					}
				}

				device.data.btn.Add(control.code, ddb);
			}
			else if (control.type == EvdevInputType.AbsoluteAxis) {

				control.name = "ABS_" + control.code;
				foreach (CKeyMetadata m in metaAxis) {
					if (m.code == control.code) {
						control.name = m.name;
					}
				}

				if ((control.name.EndsWith("X")) || (control.name.EndsWith("Y")) || (control.name.EndsWith("Z"))) {
					string name = control.name.Substring(0, control.name.Length - 1);
					string key = name + "X";

					if (device.data.abs.ContainsKey(key)) {
						DeviceDataAxis d = device.data.abs[key];
						if (control.name.EndsWith("X")) {
							d.x = new();
							d.x.id = control.code;
							d.x.sys = control;
						}
						else if (control.name.EndsWith("Y")) {
							d.y = new();
							d.y.id = control.code;
							d.y.sys = control;
						}
						else {
							d.z = new();
							d.z.id = control.code;
							d.z.sys = control;
						}
					}
					else {
						if (name.EndsWith("_")) {
							name = name.Substring(0, name.Length - 1);
						}

						DeviceDataAxis dda = new DeviceDataAxis();
						dda.name = name;

						if (control.name.EndsWith("X")) {
							dda.x = new();
							dda.x.id = control.code;
							dda.x.sys = control;
						}
						else if (control.name.EndsWith("Y")) {
							dda.y = new();
							dda.y.id = control.code;
							dda.y.sys = control;
						}
						else {
							dda.z = new();
							dda.z.id = control.code;
							dda.z.sys = control;
						}

						device.data.abs.Add(key, dda);
					}
				}
				else {
					DeviceDataAxis dda = new DeviceDataAxis();
					dda.name = control.name;
					dda.x = new();
					dda.x.id = control.code;
					dda.x.sys = control;
					device.data.abs.Add(control.name, dda);
				}
			}
			else if (control.type == EvdevInputType.RelativeAxis) {

				control.name = "REL_" + control.code;
				foreach (CKeyMetadata m in metaRelative) {
					if (m.code == control.code) {
						control.name = m.name;
					}
				}

				if ((control.name.EndsWith("X")) || (control.name.EndsWith("Y")) || (control.name.EndsWith("Z"))) {
					string name = control.name.Substring(0, control.name.Length - 1);
					string key = name + "X";

					if (device.data.rel.ContainsKey(key)) {
						DeviceDataAxis d = device.data.rel[key];
						if (control.name.EndsWith("X")) {
							d.x = new();
							d.x.id = control.code;
							d.x.sys = control;
						}
						else if (control.name.EndsWith("Y")) {
							d.y = new();
							d.y.id = control.code;
							d.y.sys = control;
						}
						else {
							d.z = new();
							d.z.id = control.code;
							d.z.sys = control;
						}
					}
					else {
						if (name.EndsWith("_")) {
							name = name.Substring(0, name.Length - 1);
						}

						DeviceDataAxis dda = new DeviceDataAxis();
						dda.name = name;

						if (control.name.EndsWith("X")) {
							dda.x = new();
							dda.x.id = control.code;
							dda.x.sys = control;
						}
						else if (control.name.EndsWith("Y")) {
							dda.y = new();
							dda.y.id = control.code;
							dda.y.sys = control;
						}
						else {
							dda.z = new();
							dda.z.id = control.code;
							dda.z.sys = control;
						}

						device.data.rel.Add(key, dda);
					}
				}
				else {
					DeviceDataAxis dda = new DeviceDataAxis();
					dda.name = control.name;
					dda.x = new();
					dda.x.id = control.code;
					dda.x.sys = control;
					device.data.abs.Add(control.name, dda);
				}
			}
		}


		using (var reader = new EvdevStateReader (device.info.devNode)) {
			var state = reader.ReadCurrentState();

			foreach (var key in state.keys) {
				DeviceDataButton d = device.data.btn[key.Key];
				d.state = true;
				d.detected = true;
			}

			foreach (var abs in state.abs) {
				DeviceDataRange d = device.data.AbsRange(abs.Key);
				if (d != null) {
					d.min = abs.Value;
					d.max = abs.Value;
					d.value = abs.Value;
					d.detected = true;
				}
			}
		}
	}

	private void ScanSystem ()
	{
		deviceList = new List<string>();
		inputDevices = new();
		var devices = EvdevDeviceReader.Scan();
		foreach (InputDeviceInfo device in devices) {
			if (string.IsNullOrEmpty(device.vendorId) || string.IsNullOrEmpty(device.productId)) {
				continue;
			}
			if (Presets.ignored.Contains(device.vendorId + ":" + device.productId)) {
				continue;
			}
			var extra = InputDeviceDetails.Query(device);

			EvdevCapabilities cla = EvdevDeviceReader.Probe(device.devNode);
			EvdevDeviceReader.SetDeviceInfoControls(device);

			InputDevice dev = new InputDevice() {
				info = device,
				extended = extra,
				cap = cla,
			};

			SetDeviceData(dev);

			inputDevices.Add(device.devNode, dev);

			deviceList.Add(device.devNode);
		}
		StartCoroutine(StartListening());
	}

	private IEnumerator StartListening ()
	{
		yield return new WaitForSeconds(1);
	}

	private IEnumerator UpdateLayoutGroup (VerticalLayoutGroup target)
	{
		target.enabled = false;
		yield return new WaitForEndOfFrame();
		target.enabled = true;
	}

	private void ClearPanel ()
	{
		detailsTitle.text = "";
		foreach (Transform t in buttonsPanel) {
			Destroy(t.gameObject);
		}
		foreach (Transform t in axisPanel) {
			Destroy(t.gameObject);
		}
	}

	private void OnDeviceClick (InputDevice device)
	{
		ClearPanel();

		if (!string.IsNullOrWhiteSpace(device.extended.product)) {
			detailsTitle.text = device.extended.manufacturer + " " + device.extended.product+ " " + device.extended.serial + " " + device.info.name;
		}
		else if (!string.IsNullOrWhiteSpace(device.info.name)) {
			detailsTitle.text = device.info.name;
		}
		else {
			detailsTitle.text = "Unknown Device";
		}

		detailsTitle.GetComponent<Button>().onClick.AddListener(() => {
			HideSidepanels();
			deviceDetailsPanel.SetActive(device);
		});

		deviceBtnGO = new();
		deviceAbsGO = new();
		deviceRelGO = new();

		foreach (KeyValuePair<string, DeviceDataAxis> d in device.data.abs) {
			DeviceAxisInput go = Instantiate(axisInputPrefab, axisPanel);
			deviceAbsGO.TryAdd(device.info.devNode, new());
			if (d.Value.x != null) {
				deviceAbsGO[device.info.devNode].Add(d.Value.x.id, go);
			}
			if (d.Value.y != null) {
				deviceAbsGO[device.info.devNode].Add(d.Value.y.id, go);
			}
			if (d.Value.z != null) {
				deviceAbsGO[device.info.devNode].Add(d.Value.z.id, go);
			}
			go.title.text = d.Value.name;
			go.SetActive(device, d.Key, true);

			go.GetComponent<Button>().onClick.AddListener(() => {
				HideSidepanels();
				deviceAxisPanel.SetActive(device, d.Key, true);

				activeDevicePath = device.info.devNode;
				activeInputIds = new();
				if (d.Value.x != null) {
					activeInputIds.Add(d.Value.x.id);
				}
				if (d.Value.y != null) {
					activeInputIds.Add(d.Value.y.id);
				}
				if (d.Value.z != null) {
					activeInputIds.Add(d.Value.z.id);
				}
			});
		}
		foreach (KeyValuePair<string, DeviceDataAxis> d in device.data.rel) {
			DeviceAxisInput go = Instantiate(axisInputPrefab, axisPanel);
			deviceRelGO.TryAdd(device.info.devNode, new());
			if (d.Value.x != null) {
				deviceRelGO[device.info.devNode].Add(d.Value.x.id, go);
			}
			if (d.Value.y != null) {
				deviceRelGO[device.info.devNode].Add(d.Value.y.id, go);
			}
			if (d.Value.z != null) {
				deviceRelGO[device.info.devNode].Add(d.Value.z.id, go);
			}
			go.title.text = d.Value.name;
			go.SetActive(device, d.Key, false);

			go.GetComponent<Button>().onClick.AddListener(() => {
				HideSidepanels();
				deviceAxisPanel.SetActive(device, d.Key, false);

				activeDevicePath = device.info.devNode;
				activeInputIds = new();
				if (d.Value.x != null) {
					activeInputIds.Add(d.Value.x.id);
				}
				if (d.Value.y != null) {
					activeInputIds.Add(d.Value.y.id);
				}
				if (d.Value.z != null) {
					activeInputIds.Add(d.Value.z.id);
				}
			});
		}
		foreach (KeyValuePair<int, DeviceDataButton> d in device.data.btn) {
			DeviceButtonInput go = Instantiate(buttonInputPrefab, buttonsPanel);
			go.text.text = device.data.GetButtonName(d.Key);
			deviceBtnGO.TryAdd(device.info.devNode, new());
			deviceBtnGO[device.info.devNode].Add(d.Key, go);

			if (d.Value.state == true) {
				go.SetDown();
			}

			go.GetComponent<Button>().onClick.AddListener(() => {
				HideSidepanels();
				deviceButtonPanel.SetActive(device, d.Key);

				activeDevicePath = device.info.devNode;
				activeInputIds = new();
				activeInputIds.Add(d.Key);
			});
		}

		LayoutRebuilder.ForceRebuildLayoutImmediate(deviceInfoTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(axisPanel.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(buttonsPanel.GetComponent<RectTransform>());
		StartCoroutine(UpdateLayoutGroup(deviceInfoTransform.GetComponent<VerticalLayoutGroup>()));

		HideSidepanels();
		deviceDetailsPanel.SetActive(device);
	}

	private void ListDevices ()
	{
		foreach (Transform child in scrollPanel) {
			Destroy(child.gameObject);
		}
		foreach (KeyValuePair<string, InputDevice> kvp in inputDevices) {
			InputDevice device = kvp.Value;
			if (!device.cap.hasany()) {
				continue;
			}

			var btn = Instantiate(buttonPrefab, scrollPanel);
			if (!string.IsNullOrWhiteSpace(device.extended.product)) {
				btn.title.text = device.extended.manufacturer + " " + device.extended.product+ " " + device.extended.serial + " " + device.info.name;
			}
			else if (!string.IsNullOrWhiteSpace(device.info.name)) {
				btn.title.text = device.info.name;
			}
			else {
				btn.title.text = "Unknown Device";
			}

			if (device.cap.trackit()) {
				btn.SetBright();
				btn.sub.text = "Input";
			}
			else {
				btn.SetDim();
				btn.sub.text = "Device";
			}

			btn.GetComponent<Button>().onClick.AddListener(() => OnDeviceClick(device));
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(scrollPanel.GetComponent<RectTransform>());
	}

	private void Start ()
	{
		ClearPanel();

		metaKeys = CHeaderScanner.FetchKeysWithComments();
		metaAxis = CHeaderScanner.FetchAxisWithComments();
		metaRelative = CHeaderScanner.FetchRelativeWithComments();
		ev = new EvdevManager();

		ScanAndList();

		ev.OnEvent += (a, b, e) => {
			if (e.type == 1) {
				UnityMainThreadDispatcher.instance.Enqueue(() => {
					inputDevices[b].InputEvent(e.type, e.code, e.value);
					if (deviceBtnGO.ContainsKey(b)) {
						if (e.value == 0) {
							deviceBtnGO[b][e.code].SetUp();
						}
						else {
							deviceBtnGO[b][e.code].SetDown();
						}
						if ((deviceButtonPanel.gameObject.activeSelf) && (activeDevicePath == b) && (activeInputIds.Contains(e.code))) {
							deviceButtonPanel.SetValue();
						}
					}
				});
			}
			else if (e.type == 2) {
				UnityMainThreadDispatcher.instance.Enqueue(() => {
					inputDevices[b].InputEvent(e.type, e.code, e.value);
					if (deviceRelGO.ContainsKey(b)) {
						if ((deviceAxisPanel.gameObject.activeSelf) && (activeDevicePath == b) && (activeInputIds.Contains(e.code))) {
							DeviceDataRange a = inputDevices[b].data.RelRange(e.code);
							deviceAxisPanel.SetValue();
						}
					}
				});
			}
			else if (e.type == 3) {
				UnityMainThreadDispatcher.instance.Enqueue(() => {
					inputDevices[b].InputEvent(e.type, e.code, e.value);
					if (deviceAbsGO.ContainsKey(b)) {
						if ((deviceAxisPanel.gameObject.activeSelf) && (activeDevicePath == b) && (activeInputIds.Contains(e.code))) {
							DeviceDataRange a = inputDevices[b].data.AbsRange(e.code);
							deviceAxisPanel.SetValue();
						}
					}
				});
			}
		};
	}

	private void OnEnable ()
	{
		monitor = new InputHotplugMonitor();
		monitor.DeviceAdded += DeviceAdded;
		monitor.DeviceRemoved += DeviceRemoved;
		monitor.Start();
	}

	private void OnDisable ()
	{
		monitor.Stop();
		monitor.DeviceAdded -= DeviceAdded;
		monitor.DeviceRemoved -= DeviceRemoved;

		if (ev != null) {
			ev.Dispose();
		}
	}

	private void DeviceAdded (InputDeviceInfo device)
	{
		ScanAndList();
	}

	public void ScanAndList ()
	{
		ClearPanel();
		HideSidepanels();

		ev.Stop();
		ScanSystem();

		deviceBtnGO = new();
		deviceAbsGO = new();
		deviceRelGO = new();
		ev.Start(deviceList);

		ListDevices();
	}

	private void DeviceRemoved (InputDeviceInfo device)
	{
		ScanAndList();
	}
}
