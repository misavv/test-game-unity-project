using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class bs : MonoBehaviour
{
	[Tooltip("what to cover. empty = this object (all its renderers)")]
	[Header("what")]
	public Transform target;

	[Tooltip("on = cover box of Size instead of renderers (also used when it has no renderers)")]
	public bool useSize;

	[Tooltip("meter, around target (turns with it)")]
	public Vector3 size;

	[Tooltip("box bigger than thing on screen. 1 = exact")]
	public float scale;

	[Tooltip("added to each side, degrees of view. tiny far thing still get a box")]
	public float margin;

	public Color color;

	[Header("hand-edited lag")]
	[Tooltip("how many times per second the 'editor' move the box. less = more choppy")]
	public float editsPerSecond;

	[Range(0.05f, 1f)]
	[Tooltip("each edit close this much of the gap. less = more lag")]
	public float follow;

	[Tooltip("max chase speed, degrees of view per second. fast camera = box fall behind")]
	public float maxSpeed;

	[Tooltip("random shake each edit, part of box size")]
	public float wobble;

	[Tooltip("size change each lag, +- part. 0.1 = up to 10% bigger/smaller, width and height apart")]
	public float sizeJitter;

	[Header("hide")]
	[Tooltip("thing behind a wall = no box (else box show where it is through walls)")]
	public bool hideBehindWalls;

	public LayerMask walls;

	private static readonly RaycastHit[] css;

	private readonly List<Renderer> cst;

	private readonly Vector3[] csu;

	private Transform csv;

	private Material csw;

	private Vector2 csx;

	private Vector2 csy;

	private Vector2 csz;

	private float cta;

	private float next;

	private float ctb;

	private bool ctc;

	private Transform esj => qx();

	private void dkg(bool a)
	{
	}

	private void iiv()
	{
	}

	private bool boh(Vector3 a, Bounds b)
	{
		return false;
	}

	private void odb(bool a)
	{
	}

	private void LateUpdate()
	{
	}

	private bool hgg(Vector3 a, Vector3 b)
	{
		return false;
	}

	private void rf(Camera a)
	{
	}

	private bool rb(out Bounds a)
	{
		a = default;
		return false;
	}

	private void OnEnable()
	{
	}

	private bool re(Vector3 a, Vector3 b)
	{
		return false;
	}

	private void bcx(Camera a)
	{
	}

	private void ink(Vector2 a, Vector2 b)
	{
	}

	private void OnDisable()
	{
	}

	private bool juw(Camera a, out Vector2 b, out Vector2 c, out float d, out Bounds e)
	{
		b = default;
		c = default;
		d = default;
		e = default;
		return false;
	}

	private static Vector3 rc(int a)
	{
		return default;
	}

	private void mgy()
	{
	}

	private bool cmc(Camera a, out Vector2 b, out Vector2 c, out float d, out Bounds e)
	{
		b = default;
		c = default;
		d = default;
		e = default;
		return false;
	}

	[SpecialName]
	private Transform frc()
	{
		return null;
	}

	private bool nhu(out Bounds a)
	{
		a = default;
		return false;
	}

	[SpecialName]
	private Transform osw()
	{
		return null;
	}

	private void kcl()
	{
	}

	private void OnDestroy()
	{
	}

	private void ijj(Vector2 a, Vector2 b)
	{
	}

	private Transform qx()
	{
		return null;
	}

	private void qy(Camera a)
	{
	}

	private void luc()
	{
	}

	private void irs()
	{
	}

	private bool hzb(out Bounds a)
	{
		a = default;
		return false;
	}

	[SpecialName]
	private Transform edo()
	{
		return null;
	}

	private void rh(bool a)
	{
	}

	private bool nxr(Camera a, out Vector2 b, out Vector2 c, out float d, out Bounds e)
	{
		b = default;
		c = default;
		d = default;
		e = default;
		return false;
	}

	private void nqk()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void qz()
	{
	}

	private bool njt(Vector3 a, Vector3 b)
	{
		return false;
	}

	private void rg(Vector2 a, Vector2 b)
	{
	}

	private void nzy(Camera a)
	{
	}

	private void ive(Camera a)
	{
	}

	private void gry()
	{
	}

	private void bcc()
	{
	}

	private void dud(bool a)
	{
	}

	private void csq(Camera a)
	{
	}

	private void kga()
	{
	}

	private bool cok(Vector3 a, Vector3 b)
	{
		return false;
	}

	[SpecialName]
	private Transform lie()
	{
		return null;
	}

	private bool rd(Vector3 a, Bounds b)
	{
		return false;
	}

	private void oqy(Vector2 a, Vector2 b)
	{
	}

	private void lci()
	{
	}

	private void gep(bool a)
	{
	}

	private void hk()
	{
	}

	private bool ra(Camera a, out Vector2 b, out Vector2 c, out float d, out Bounds e)
	{
		b = default;
		c = default;
		d = default;
		e = default;
		return false;
	}

	private void dtd()
	{
	}

	private bool kzj(Camera a, out Vector2 b, out Vector2 c, out float d, out Bounds e)
	{
		b = default;
		c = default;
		d = default;
		e = default;
		return false;
	}

	private bool lec(Vector3 a, Vector3 b)
	{
		return false;
	}

	private bool fao(out Bounds a)
	{
		a = default;
		return false;
	}
}
