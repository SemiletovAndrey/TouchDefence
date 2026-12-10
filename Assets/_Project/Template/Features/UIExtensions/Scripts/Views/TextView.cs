using TMPro;
using UnityEngine;

namespace Template.Features.UIExtensions
{
    public class TextView : MonoBehaviour, IView
    {
        [SerializeField] private TextMeshProUGUI _text;

        public void SetText(string text)
        {
            _text.text = text;
        }
    }
}