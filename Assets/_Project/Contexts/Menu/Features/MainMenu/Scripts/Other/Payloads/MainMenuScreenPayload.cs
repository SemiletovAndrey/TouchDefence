using System;
using Template.Features.ScreenNavigator;

namespace Menu.Features.MainMenu.Scripts
{
    public class MainMenuScreenPayload : BaseNavigationItemPayload
    {
        public Action<int> OnPlay { get; }
        
        public MainMenuScreenPayload(Action<int> onPlay)
        {
            OnPlay = onPlay;
        }
    }
}