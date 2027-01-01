using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

public class dj : MonoBehaviour
{
	[Tooltip("save name it give. KeySpawn 'Need' in other map must be same")]
	public string give;

	[Tooltip("touch this with hand = open. empty = collider on this object. Is Trigger ok")]
	public Collider handle;

	[Tooltip("Animator with your open animation. stay OFF till open (gate keep scene pose), then play. empty = first Animator on this or children")]
	[Header("open (all optional)")]
	public Animator anim;

	[Tooltip("state in Animator to play. empty = its default state (orange one)")]
	public string openState;

	public AudioClip openSound;

	[Range(0f, 1f)]
	public float openVolume;

	[Tooltip("these turn ON when open (key model, light...)")]
	public GameObject[] showOnOpen;

	[Tooltip("these turn OFF when open (lock, wall...)")]
	public GameObject[] hideOnOpen;

	[Tooltip("anything else you want when open")]
	public UnityEvent onOpen;

	private bool dmm;

	private void biv()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void naj()
	{
	}

	private void he()
	{
	}

	private void fty()
	{
	}

	private void Awake()
	{
	}

	public void Open()
	{
	}

	private void cyy()
	{
	}

	private void ekh()
	{
	}

	private void kgs()
	{
	}

	private void Update()
	{
	}

	private void jde()
	{
	}
}
