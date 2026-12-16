namespace Ninefold.Core.Content
{
    // Route policy only. It neither selects missions nor opens or mutates profiles.
    public static class FrontiersMenuNavigation
    {
        public enum Page { Home, Battles, Missions, Briefing, Squad, Collection, OtherModes, Settings, Completion, Guide }

        public static Page BriefingParent(Page source, bool campaign, bool mode)
        {
            // Explicit entry points return to where the player came from.
            if(source==Page.Home || source==Page.Settings)return source;
            if(mode)return Page.OtherModes;
            return campaign?Page.Missions:Page.Home;
        }

        public static Page? Back(Page page, Page briefingParent, Page guideParent, bool unitDetail) => page switch
        {
            Page.Missions => Page.Battles,
            Page.Briefing => briefingParent,
            Page.Squad => Page.Briefing,
            Page.Collection => unitDetail?Page.Collection:(Page?)null,
            Page.Settings => Page.Home,
            Page.Completion => Page.Battles,
            Page.Guide => guideParent==Page.Settings?Page.Settings:Page.Home,
            _ => null
        };

        public static Page ActiveTab(Page page, Page briefingParent) => page switch
        {
            Page.Briefing or Page.Squad => briefingParent switch
            {
                Page.OtherModes => Page.OtherModes,
                Page.Home or Page.Settings => Page.Home,
                _ => Page.Battles
            },
            Page.Battles or Page.Missions or Page.Completion => Page.Battles,
            Page.OtherModes => Page.OtherModes,
            Page.Collection => Page.Collection,
            _ => Page.Home
        };

        public static string Title(Page page) => page switch
        {
            Page.Battles => "Campaigns",
            Page.Missions => "Campaign path",
            Page.Briefing => "Mission briefing",
            Page.Squad => "Squad",
            Page.Collection => "Units",
            Page.OtherModes => "Missions",
            Page.Settings => "Settings",
            Page.Completion => "Campaign complete",
            Page.Guide => "How to play",
            _ => "Home"
        };

        public static bool IsPrimary(Page page) =>
            page==Page.Home || page==Page.Battles || page==Page.OtherModes || page==Page.Collection;

        // Nothing in a re-tap should cancel an offer or reset a list.
        // Units detail is an explicit exception: the Units tab returns to its list.
        public static bool TabChangesPage(Page current, Page target, bool unitDetail) =>
            IsPrimary(target) && (current!=target || (target==Page.Collection && unitDetail));
    }
}
