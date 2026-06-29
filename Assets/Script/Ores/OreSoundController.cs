using UnityEngine;

public class OreSoundController : MonoBehaviour
{
	#region Fields
	[Header("Sounds")]
	[SerializeField] private AudioSource _advance;
	[SerializeField] private AudioSource _break;
	[SerializeField] private AudioSource _destroy;
	#endregion
	
	#region Public Methods
	public void Advance()
	{
		_advance.Play();
	}

	public void Break()
	{
		_break.Play();
	}

	public void Destroy()
	{
		_destroy.Play();
	}
	#endregion
}
