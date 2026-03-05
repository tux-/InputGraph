using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeviceButtonInput : MonoBehaviour
{
	[field: SerializeField]public TMP_Text text {get; private set;}
	[field: SerializeField]public Image border {get; private set;}
	[field: SerializeField]public Image bg {get; private set;}

	[SerializeField]private Color bgUp;
	[SerializeField]private Color bgDown;

	private bool state = false;
	private Coroutine colorRoutine1;

	public void SetUp ()
	{
		if (state == false) {
			return;
		}
		colorRoutine1 = StartCoroutine(LerpColor(bg, bgUp));
		state = false;
	}

	public void SetDown ()
	{
		if (state == true) {
			return;
		}
		if (colorRoutine1 != null) {
			StopCoroutine(colorRoutine1);
		}
		bg.color = bgDown;
		state = true;
	}

	private IEnumerator LerpColor (Image image, Color target)
	{
		float timeElapsed = 0;
		float duration = 0.1f;
		Color startColor = image.color;

		while (timeElapsed < duration) {
			float t = timeElapsed / duration;
			image.color = Color.Lerp(startColor, target, t);
			timeElapsed += Time.deltaTime;
			yield return null;
		}

		image.color = target;
	}
}
