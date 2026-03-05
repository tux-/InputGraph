using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeviceButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[field: SerializeField]public TMP_Text title {get; private set;}
	[field: SerializeField]public TMP_Text sub {get; private set;}
	[field: SerializeField]public Image border {get; private set;}
	[field: SerializeField]public Image bg {get; private set;}

	[SerializeField]private Color c_border;
	[SerializeField]private Color c_border_hover;
	[SerializeField]private Color c_bg;
	[SerializeField]private Color c_bg_hover;
	[SerializeField]private Color c_title;
	[SerializeField]private Color c_sub;

	[SerializeField]private Color d_border;
	[SerializeField]private Color d_border_hover;
	[SerializeField]private Color d_bg;
	[SerializeField]private Color d_bg_hover;
	[SerializeField]private Color d_title;
	[SerializeField]private Color d_sub;

	private bool isBright = false;
	private Coroutine colorRoutine1;
	private Coroutine colorRoutine2;

	public void OnPointerEnter (PointerEventData eventData)
	{
		if (colorRoutine1 != null) {
			StopCoroutine(colorRoutine1);
		}
		if (colorRoutine2 != null) {
			StopCoroutine(colorRoutine2);
		}
		if (isBright) {
			colorRoutine1 = StartCoroutine(LerpColor(border, c_border_hover));
			colorRoutine2 = StartCoroutine(LerpColor(bg, c_bg_hover));
		}
		else {
			colorRoutine1 = StartCoroutine(LerpColor(border, d_border_hover));
			colorRoutine2 = StartCoroutine(LerpColor(bg, d_bg_hover));
		}
	}

	public void OnPointerExit (PointerEventData eventData)
	{
		if (colorRoutine1 != null) {
			StopCoroutine(colorRoutine1);
		}
		if (colorRoutine2 != null) {
			StopCoroutine(colorRoutine2);
		}
		if (isBright) {
			colorRoutine1 = StartCoroutine(LerpColor(border, c_border));
			colorRoutine2 = StartCoroutine(LerpColor(bg, c_bg));
		}
		else {
			colorRoutine1 = StartCoroutine(LerpColor(border, d_border));
			colorRoutine2 = StartCoroutine(LerpColor(bg, d_bg));
		}
	}

	private IEnumerator LerpColor (Image image, Color target)
	{
		float timeElapsed = 0;
		float duration = 0.1f;
		Color startColor = image.color;

		while (timeElapsed < duration)
		{
			float t = timeElapsed / duration;
			image.color = Color.Lerp(startColor, target, t);
			timeElapsed += Time.deltaTime;
			yield return null;
		}

		image.color = target;
	}

	public void SetBright ()
	{
		isBright = true;
		title.color = c_title;
		sub.color = c_sub;
		border.color = c_border;
		bg.color = c_bg;
	}

	public void SetDim ()
	{
		isBright = false;
		title.color = d_title;
		sub.color = d_sub;
		border.color = d_border;
		bg.color = d_bg;
	}
}
