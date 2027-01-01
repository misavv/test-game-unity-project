using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteAlways]
public class ColorGrade : MonoBehaviour
{
	public class j
	{
		public Color? cko;

		public float? ckp;

		public float? ckq;

		public float? ckr;

		public float cks;
	}

	[Tooltip("Hidden/Gorilla/Color Grade. reference here = shader go in build")]
	public Shader shader;

	[Range(-3f, 3f)]
	public float exposure;

	[Range(0f, 2f)]
	public float contrast;

	[Range(0f, 2f)]
	public float saturation;

	[ColorUsage(false)]
	public Color tint;

	[ColorUsage(false)]
	[Tooltip("color of shadows. white = nothing")]
	public Color shadows;

	[Tooltip("color of bright parts. white = nothing")]
	[ColorUsage(false)]
	public Color highlights;

	private static readonly int ckt;

	private static readonly int cku;

	private static readonly int ckv;

	private static readonly int ckw;

	private static readonly int ckx;

	private static readonly int cky;

	private static readonly List<j> ckz;

	private Material cla;

	private bool clb;

	[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
	private static void Clear()
	{
	}

	[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
	private static void odv()
	{
	}

	public static void koz(j a)
	{
	}

	private void Reset()
	{
	}

	public static void gw(j a)
	{
	}

	private void ixq(RenderTexture source, RenderTexture destination)
	{
	}

	[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
	private static void knf()
	{
	}

	public static void gx(j a)
	{
	}

	public static void bsh(j a)
	{
	}

	private void Update()
	{
	}

	public static void opk(j a)
	{
	}

	[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
	private static void hez()
	{
	}

	public static void eqb(j a)
	{
	}

	public static void izj(j a)
	{
	}

	public static void jni(j a)
	{
	}

	public static void fsl(j a)
	{
	}

	[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
	private static void dxv()
	{
	}

	private void OnDisable()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
	}
}
