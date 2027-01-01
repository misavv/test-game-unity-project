using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class i : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Serializable]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	public class PuzzleTarget
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Image image;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Sprite changedSprite;

		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public bool activated;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Targets")]
	public PuzzleTarget[] targets;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Completion")]
	public GameObject puzzleRoot;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject finalImage;

	[Header("Drag Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool returnToStartOnRelease;

	private RectTransform ckg;

	private RectTransform ckh;

	private Canvas cki;

	private Vector2 ckj;

	private Vector2 ckk;

	private int ckl;

	private bool ckm;

	private readonly Vector3[] ckn;

	private void fsa()
	{
	}

	private void coh()
	{
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnDrag(PointerEventData eventData)
	{
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	public void cdy(PointerEventData eventData)
	{
	}

	public void lqd(PointerEventData eventData)
	{
	}

	private void gt()
	{
	}

	private Rect hi(RectTransform a)
	{
		return default;
	}

	private Rect gu(RectTransform a)
	{
		return default;
	}

	private Rect njl(RectTransform a)
	{
		return default;
	}

	private void nbc()
	{
	}

	private void bxt()
	{
	}

	private Rect nls(RectTransform a)
	{
		return default;
	}

	public void lrm(PointerEventData eventData)
	{
	}

	private void gv()
	{
	}

	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	public void OnEndDrag(PointerEventData eventData)
	{
	}

	public void gkb(PointerEventData eventData)
	{
	}

	public void bem(PointerEventData eventData)
	{
	}

	public void fdz(PointerEventData eventData)
	{
	}

	private void bxd()
	{
	}

	public void fsc(PointerEventData eventData)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void lqu()
	{
	}

	public void mmk(PointerEventData eventData)
	{
	}

	public void mok(PointerEventData eventData)
	{
	}
}
