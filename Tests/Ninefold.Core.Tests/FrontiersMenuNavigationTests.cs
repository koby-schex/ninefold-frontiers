using System;
using System.Collections.Generic;
using Nav = Ninefold.Core.Content.FrontiersMenuNavigation;
using Page = Ninefold.Core.Content.FrontiersMenuNavigation.Page;

internal static partial class Program
{
    private static IEnumerable<(string Name, Action Run)> FrontiersMenuNavigationTests()
    {
        yield return ("Campaign and mode briefings return through their own parent paths", MenuBriefingParents);
        yield return ("Squad drill-down keeps the source tab selected", MenuSquadKeepsTab);
        yield return ("Settings and help return to their originating screens", MenuSettingsAndGuide);
        yield return ("Four primary tabs are stable and re-taps are non-destructive", MenuPrimaryTabRetaps);
    }

    private static void MenuBriefingParents()
    {
        Equal(Page.Home,Nav.BriefingParent(Page.Home,true,false));
        Equal(Page.Settings,Nav.BriefingParent(Page.Settings,false,false));
        Equal(Page.Missions,Nav.BriefingParent(Page.Missions,true,false));
        Equal(Page.Missions,Nav.BriefingParent(Page.Briefing,true,false)); // next/retry from results
        Equal(Page.OtherModes,Nav.BriefingParent(Page.OtherModes,false,true));
        Equal(Page.OtherModes,Nav.BriefingParent(Page.Briefing,false,true));
        Equal(Page.Home,Nav.BriefingParent(Page.Briefing,false,false));
        Equal<Page?>(Page.Battles,Nav.Back(Page.Missions,Page.Missions,Page.Home,false));
        Equal<Page?>(Page.Battles,Nav.Back(Page.Completion,Page.Missions,Page.Home,false));
    }

    private static void MenuSquadKeepsTab()
    {
        foreach(var (parent,tab) in new[]{
            (Page.Missions,Page.Battles),(Page.OtherModes,Page.OtherModes),
            (Page.Home,Page.Home),(Page.Settings,Page.Home)})
        {
            Equal(tab,Nav.ActiveTab(Page.Briefing,parent));
            Equal(tab,Nav.ActiveTab(Page.Squad,parent));
            Equal<Page?>(Page.Briefing,Nav.Back(Page.Squad,parent,Page.Home,false));
            Equal<Page?>(parent,Nav.Back(Page.Briefing,parent,Page.Home,false));
        }
    }

    private static void MenuSettingsAndGuide()
    {
        Equal<Page?>(Page.Home,Nav.Back(Page.Settings,Page.Missions,Page.Home,false));
        Equal<Page?>(Page.Home,Nav.Back(Page.Guide,Page.Missions,Page.Home,false));
        Equal<Page?>(Page.Settings,Nav.Back(Page.Guide,Page.Missions,Page.Settings,false));
        Equal(Page.Home,Nav.ActiveTab(Page.Guide,Page.OtherModes));
        Equal(Page.Home,Nav.ActiveTab(Page.Settings,Page.OtherModes));
    }

    private static void MenuPrimaryTabRetaps()
    {
        var titles=new HashSet<string>(StringComparer.Ordinal);
        int primary=0;
        foreach(Page page in Enum.GetValues(typeof(Page)))
        {
            if (!Nav.IsPrimary(page))
            {
                Equal(false,Nav.TabChangesPage(Page.Home,page,false));
                continue;
            }
            primary++;
            Equal(true,titles.Add(Nav.Title(page)));
            Equal(false,Nav.TabChangesPage(page,page,false));
            Equal<Page?>(null,Nav.Back(page,Page.Missions,Page.Home,false));
        }
        Equal(4,primary);
        Equal(true,Nav.TabChangesPage(Page.Collection,Page.Collection,true));
        Equal<Page?>(Page.Collection,Nav.Back(Page.Collection,Page.Missions,Page.Home,true));
        Equal(true,Nav.TabChangesPage(Page.Briefing,Page.OtherModes,false));
    }
}
