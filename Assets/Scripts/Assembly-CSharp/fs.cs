using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class fs : MonoBehaviour
{
	[Tooltip("1 2 3 4 5 = types that, del = erase one, enter = join code (empty = back to public), open = the 'private code' button under player list")]
	public string key;

	[Tooltip("the button picture. its size = where you can press")]
	public SpriteRenderer box;

	public TextMesh label;

	[Range(0f, 1f)]
	[Tooltip("how much lighter the box gets when a ray points at it")]
	public float hoverLight;

	[Tooltip("ray points at it = this much bigger (.15 = 15%). 0 = no")]
	[Range(0f, 1f)]
	public float hoverGrow;

	[NonSerialized]
	public bool hover;

	[NonSerialized]
	public float flash;

	[NonSerialized]
	public int hoverFrame;

	private Color eji;

	public bool cdp(Ray a, out float b)
	{
		b = default;
		return false;
	}

	public void cdq()
	{
	}

	public void cgn()
	{
	}

	public bool vv(Ray a, out float b)
	{
		b = default;
		return false;
	}

	private void Awake()
	{
	}

	public bool lkf(Ray a, out float b)
	{
		b = default;
		return false;
	}

	public bool bav(Ray a, out float b)
	{
		b = default;
		return false;
	}

	public void cdo(Color a)
	{
	}

	public bool bqm(Ray a, out float b)
	{
		b = default;
		return false;
	}

	public void lro()
	{
	}

	public void mgj()
	{
	}

	public void lji()
	{
	}
}
