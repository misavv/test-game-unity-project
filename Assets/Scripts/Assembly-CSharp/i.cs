using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class i : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Serializable]
	public class PuzzleTarget
	{
		public Image image;

		public Sprite changedSprite;

		[HideInInspector]
		public bool activated;
	}

	[Header("Targets")]
	public PuzzleTarget[] targets;

	[Header("Completion")]
	public GameObject puzzleRoot;

	public GameObject finalImage;

	[Header("Drag Settings")]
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

	public void OnDrag(PointerEventData eventData)
	{
	}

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
