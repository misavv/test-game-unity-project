using OPS.Obfuscator.Attribute;
using UnityEngine;

public class br : MonoBehaviour
{
	[Tooltip("random one each time")]
	public AudioClip[] clips;

	[Tooltip("seconds between sounds (random min, max)")]
	public Vector2 every;

	[Tooltip("this far behind your head, meter (min, max)")]
	public Vector2 distance;

	[Range(0f, 90f)]
	[Tooltip("random to the side, degree. 0 = exactly behind")]
	public float spread;

	[Range(0f, 1f)]
	public float volume;

	[Tooltip("random pitch (min, max). 1 1 = no change")]
	public Vector2 pitch;

	[Tooltip("past this far = silent, meter")]
	public float hearDistance;

	private AudioSource csg;

	private float next;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void qs()
	{
	}

	private static float qt(Vector2 a)
	{
		return 0f;
	}

	private static float fpx(Vector2 a)
	{
		return 0f;
	}

	public void mmf()
	{
	}

	private static float ug(Vector2 a)
	{
		return 0f;
	}

	private void dfv()
	{
	}
}
