using Template.Features.UIExtensions;
using UnityEngine;

namespace Persistance.Features.PlayerStats
{
    public class PlayerStatsView : MonoBehaviour, IPlayerStatsView
    {
        [SerializeField] private IconTextView _playerStatsIconTextView;
        
        public IconTextView PlayerStatsIconTextView => _playerStatsIconTextView;
    }
}