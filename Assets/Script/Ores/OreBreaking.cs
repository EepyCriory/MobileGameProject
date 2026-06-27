using UnityEngine;
using UnityEngine.UI;

public class OreBreaking : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Breaking Images")]
	[SerializeField] private Image _breakImg;
	[SerializeField] private Sprite _25;
	[SerializeField] private Sprite _50;
	[SerializeField] private Sprite _75;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        _breakImg.sprite = null;
        _breakImg.color = new Color(1f, 1f, 1f, 0f);
    }
    #endregion

    #region Public Methods
    public void OreDamaged(int breakingSplit)
    {
        switch (breakingSplit)
        {
            case 25:
                _breakImg.sprite = _25;
                _breakImg.color = new Color(1f, 1f, 1f, 1f);
                break;
            case 50:
                _breakImg.sprite = _50;
                _breakImg.color = new Color(1f, 1f, 1f, 1f);
                break;
            case 75:
                _breakImg.sprite = _75;
                _breakImg.color = new Color(1f, 1f, 1f, 1f);
                break;
            case 100:
                _breakImg.sprite = null;
                _breakImg.color = new Color(1f, 1f, 1f, 0f);
                break;
        }
    }
    #endregion
}
