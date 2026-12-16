using System;
using System.Collections;
using System.IO;
using System.Linq;
using Ninefold.Core.Combat;
using Ninefold.Core.Content;
using Ninefold.Core.Flow;
using Ninefold.Core.Missions;
using Nav = Ninefold.Core.Content.FrontiersMenuNavigation;
using Page = Ninefold.Core.Content.FrontiersMenuNavigation.Page;
using Ninefold.Core.Persistence;
using Ninefold.Core.Progression;
using Ninefold.Core.Views;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ninefold.Presentation
{
    /// <summary>Abstract integration host, not production content. All rules and writes go through core views.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class FrontiersPlaytest : MonoBehaviour
    {
        public Camera BattlefieldCamera;
        public Material FixtureMaterial;
        [Tooltip("Optional approved unit-specific runtime prefabs. Also loaded from Resources/Battle/BattleUnitVisuals.")]
        public FrontiersBattleVisualCatalog BattleVisualCatalog;
        public StyleSheet ScreenStyles;
        private ContentCatalog catalog;
        private MissionPresentation menu;
        private BattleInteraction input;
        private MissionMenuView menuView;
        private InteractionView battleView;
        private Label turnCue;
        private string announcedAttempt;
        private long announcedActivation;
        private float turnCueUntil;
        private PlaytestBattlefield field;
        private WorldFiveRosterPreviewSource rosterStudio;
        private VisualElement root, safe, content, surface, controls, heading, homeBackdrop, battleRadar;
        private Label notice;
        private ScrollView menuScroll;
        private Page renderedPage;
        private string renderedUnit;
        private bool renderedOffer;
        private string savePath, inspectedUnit, message = "Your progress saves automatically.";
        private enum CollectionFilter { All, Owned, Locked }
        private CollectionFilter collectionFilter = CollectionFilter.All;
        private bool collectionDetailsExpanded;
        private bool battleExitPrompt;
        private Page page;
        private Page briefingParent = Page.Missions, guideParent = Page.Home;
        private string missionListReturnCampaign;
        private Vector2? menuReturnOffset;
        private Vector2 missionListReturnOffset;
        private int missionListReturnWindow = -1;
        private Vector2? modesReturnOffset, rosterReturnOffset;
        private string selectedCampaign, squadInspection;
        private int missionWindow=-1;
        private bool dirty, fatal, suspended, reducedMotion, inBattle, legacyProfile, worldFiveSlice, actOneStudy, varietyStudy, wildlifeStudy;
        private bool showDiagnostics, showDeveloperTools, showResultDetails, showSquadHelp;
        private FrontierMode? expandedModeDetails;
        // Pause and focus are independent on iOS and in the Editor. Treat
        // either loss as suspended; restore only after both return.
        private bool appPaused, appFocused = true, reloadAfterInterruption;
        private Coroutine playback;
        private int pointer = -1;
        private Vector2 pointerStart;
        private bool battleDetails;
        private bool sharedControlsLoaded;
        private Texture2D settingsGearTexture;
        private string battleRejection;
        private string lastTapUnitId;
        private float lastTapUnitTime;
        private const float AttackDoubleTapWindow = 0.65f;

        private void Start()
        {
            reducedMotion = PlayerPrefs.GetInt("Ninefold.ReducedMotion", 0) == 1;
            var document = GetComponent<UIDocument>();
            if (document.panelSettings == null)
            {
                Debug.LogError("Playtest UI has no Panel Settings. Stop Play and run Ninefold > Playtest > Create or Open Integration Scene to repair the reference.", this);
                enabled = false; return;
            }
            root = document.rootVisualElement;
            if (ScreenStyles != null) root.styleSheets.Add(ScreenStyles);
            // Opt-in brand primitives load before approved per-screen styles. No screen
            // acquires nf- classes in this pass, so existing presentation is unchanged.
            var foundationStyles = Resources.Load<StyleSheet>(PlaytestRevision.FoundationResource);
            if (foundationStyles != null) root.styleSheets.Add(foundationStyles);
            else Debug.LogWarning("Ninefold interface foundation styles are missing. Check project import.", this);
            root.AddToClassList("root");
            var homeStyles = Resources.Load<StyleSheet>("Home/Home");
            if (homeStyles != null) root.styleSheets.Add(homeStyles);
            var campaignStyles = Resources.Load<StyleSheet>("Home/Campaign");
            if (campaignStyles != null) root.styleSheets.Add(campaignStyles);
            var unitStyles = Resources.Load<StyleSheet>("Home/Units");
            if (unitStyles != null) root.styleSheets.Add(unitStyles);
            var battleStyles = Resources.Load<StyleSheet>("Home/Battle");
            if (battleStyles != null) root.styleSheets.Add(battleStyles);
            var resultStyles = Resources.Load<StyleSheet>("Home/Results");
            if (resultStyles != null) root.styleSheets.Add(resultStyles);
            var sharedControls = Resources.Load<StyleSheet>(PlaytestRevision.ControlsResource);
            sharedControlsLoaded = sharedControls != null;
            if (sharedControlsLoaded) root.styleSheets.Add(sharedControls);
            else Debug.LogError("Shared playtest controls are missing. Pull the complete project and check import errors.", this);
            // Home-only accents come after shared controls so the approved sanctuary
            // can adopt the interface foundation without changing any other screen.
            var homePolish = Resources.Load<StyleSheet>("Home/HomePolish");
            if (homePolish != null) root.styleSheets.Add(homePolish);
            else Debug.LogWarning("Home polish styles are missing. Check project import.", this);
            // Scoped to the campaign selection overview. Load last so its compact
            // cards and nav intentionally override the older full-screen prototype.
            var campaignClarity = Resources.Load<StyleSheet>("Home/CampaignClarity");
            if (campaignClarity != null) root.styleSheets.Add(campaignClarity);
            else Debug.LogWarning("Campaign clarity styles are missing. Check project import.", this);
            // Mission list and briefing get a strictly scoped layer of their own.
            var missionClarity = Resources.Load<StyleSheet>("Home/MissionClarity");
            if (missionClarity != null) root.styleSheets.Add(missionClarity);
            else Debug.LogWarning("Mission clarity styles are missing. Check project import.", this);
            // Collection-specific density and disclosure rules load last.
            // They never affect squad cards, battle or other menu views.
            var collectionClarity = Resources.Load<StyleSheet>("Home/CollectionClarity");
            if (collectionClarity != null) root.styleSheets.Add(collectionClarity);
            else Debug.LogWarning("Collection clarity styles are missing. Check project import.", this);
            // Consolidate bottom tabs and the remaining non-battle menu density.
            // Loaded after all screen-specific sheets for explicit priority.
            var mobileShell = Resources.Load<StyleSheet>("Home/MobileShell");
            if (mobileShell != null) root.styleSheets.Add(mobileShell);
            else Debug.LogWarning("Mobile shell styles are missing. Check project import.", this);
            // Final presentation layer: native game-lobby actions and tactical
            // console UI. No combat HUD selectors or new canon art.
            var gameApp = Resources.Load<StyleSheet>("Home/GameApp");
            if (gameApp != null) root.styleSheets.Add(gameApp);
            else Debug.LogWarning("Game app styles are missing. Check project import.", this);
            // Scoped visual-first primitives. The separate 3D-model pipeline
            // may provide textures through FrontiersPreviewRegistry later.
            var visualFoundation = Resources.Load<StyleSheet>("Home/VisualFoundation02");
            if (visualFoundation != null) root.styleSheets.Add(visualFoundation);
            else Debug.LogWarning("Visual foundation 02 styles are missing. Check project import.", this);
            // Roster thumbnails belong to Collection only and are safely
            // optional until production preview textures are registered.
            var collectionVisual = Resources.Load<StyleSheet>("Home/CollectionVisual03");
            if (collectionVisual != null) root.styleSheets.Add(collectionVisual);
            else Debug.LogWarning("Collection visual styles are missing. Check project import.", this);
            // Applies only to Campaign overview, Mission Path and Briefing.
            // Unit previews/model systems and battlefield gameplay are untouched.
            var campaignMissionVisual = Resources.Load<StyleSheet>("Home/CampaignMissionVisual03");
            if (campaignMissionVisual != null) root.styleSheets.Add(campaignMissionVisual);
            else Debug.LogWarning("Campaign/mission visual styles are missing. Check project import.", this);
            // Battle-only, read-only objective wayfinding. The Work chat's
            // model and rendering assets are intentionally untouched.
            var battleGuidance = Resources.Load<StyleSheet>("Home/BattleObjectiveGuidance01");
            if (battleGuidance != null) root.styleSheets.Add(battleGuidance);
            else Debug.LogWarning("Battle objective guidance styles are missing. Check project import.", this);
            var nativeMobile = Resources.Load<StyleSheet>("Home/NativeMobileExperience01");
            if (nativeMobile != null) root.styleSheets.Add(nativeMobile);
            else Debug.LogWarning("Native mobile experience styles are missing. Check project import.", this);
            // Unified primary-tab shell is additive and leaves the approved
            // sanctuary source image and all Work-owned 3D assets untouched.
            var mainShell = Resources.Load<StyleSheet>("Home/MainShellConvergence01");
            if (mainShell != null) root.styleSheets.Add(mainShell);
            else Debug.LogWarning("Main shell convergence styles are missing. Check project import.", this);
            var touchClarity = Resources.Load<StyleSheet>("Home/TouchCombatClarity01");
            if (touchClarity != null) root.styleSheets.Add(touchClarity);
            else Debug.LogWarning("Touch combat clarity styles are missing. Check project import.", this);
            // Shared final-pass control states apply consistently across
            // Home, Campaigns, Collection, Settings and contextual screens.
            var gameWideConsistency = Resources.Load<StyleSheet>("Home/GameWideConsistency01");
            if (gameWideConsistency != null) root.styleSheets.Add(gameWideConsistency);
            else Debug.LogWarning("Game-wide consistency styles are missing. Check project import.", this);
            var layoutStyles = Resources.Load<StyleSheet>("Home/GameWideConsistency02");
            if (layoutStyles != null) root.styleSheets.Add(layoutStyles);
            else Debug.LogWarning("Game-wide layout styles are missing. Check project import.", this);
            // Latest cross-screen controls: the home gear and battle controls
            // intentionally override previous styles without touching mechanics.
            var controlRedesign = Resources.Load<StyleSheet>("Home/UnifiedControlRedesign03");
            if (controlRedesign != null) root.styleSheets.Add(controlRedesign);
            else Debug.LogWarning("Shared control redesign styles are missing.",this);
            var combatArt = Resources.Load<StyleSheet>("Home/CombatArtDirection04");
            if (combatArt != null) root.styleSheets.Add(combatArt);
            else Debug.LogWarning("Combat art direction styles are missing.",this);
            // A final, narrowly scoped mobile shell controls menu hierarchy;
            // it does not modify any gameplay art or Unity model assets.
            var playerShell = Resources.Load<StyleSheet>("Home/PlayerShell220");
            if (playerShell != null) root.styleSheets.Add(playerShell);
            else Debug.LogWarning("Player shell 220 styles are missing.",this);
            var premiumUi = Resources.Load<StyleSheet>("Home/PremiumUI223");
            if (premiumUi != null) root.styleSheets.Add(premiumUi);
            else Debug.LogWarning("Premium UI 223 styles are missing.",this);
            var tacticalHud = Resources.Load<StyleSheet>("Home/TacticalHUD224");
            if (tacticalHud != null) root.styleSheets.Add(tacticalHud);
            else Debug.LogWarning("Tactical HUD 224 styles are missing.",this);
            var menuWayfinding = Resources.Load<StyleSheet>("Home/MenuWayfinding");
            if (menuWayfinding != null) root.styleSheets.Add(menuWayfinding);
            homeBackdrop = new VisualElement { name = "home-backdrop", pickingMode = PickingMode.Ignore };
            root.Add(homeBackdrop);
            safe = new VisualElement { name = "safe-area" }; root.Add(safe);
            heading = new VisualElement(); heading.AddToClassList("heading"); safe.Add(heading);
            Text(heading, "NINEFOLD", "brand");
            Text(heading, "F R O N T I E R S", "eyebrow");
            notice = Text(heading, message, "notice");
            content = new VisualElement { name = "screen-content" }; safe.Add(content);
            savePath = Path.Combine(Application.persistentDataPath, "AbstractPlaytest-v1");
            Guard(() => {
                if (BattlefieldCamera == null || FixtureMaterial == null) throw new InvalidOperationException("Run Ninefold > Playtest > Create or Open Integration Scene.");
                var battleModels = BattleVisualCatalog != null ? BattleVisualCatalog :
                    Resources.Load<FrontiersBattleVisualCatalog>("Battle/BattleUnitVisuals");
                field = new PlaytestBattlefield(transform, BattlefieldCamera, FixtureMaterial,battleModels);
                // Populate the existing Collection preview bridge with the same
                // source meshes/materials used by World Five battles. Respect
                // a separately supplied production preview provider.
                if (FrontiersPreviewRegistry.Source == null)
                {
                    rosterStudio = new WorldFiveRosterPreviewSource(FixtureMaterial);
                    FrontiersPreviewRegistry.Source = rosterStudio;
                }
                OpenProfile();
                // First launch should behave like a game rather than a choice of
                // independent developer save slots. Retain an unfinished legacy
                // battle/result as-is; otherwise open the existing persistent
                // 100-mission World Five profile without deleting old saves.
                if (menu.Read().Phase == MissionFlowPhase.Selection)
                    OpenWildlifeAt(Page.Home);
                Refresh();
            });
        }

        private void Update()
        {
            SampleDiagnostics();
            // Animate only the visible Collection inspection source; battle
            // and gameplay models never pay for an offscreen studio redraw.
            if (page == Page.Collection && rosterStudio != null &&
                !string.IsNullOrEmpty(inspectedUnit))
                rosterStudio.Tick(inspectedUnit, Time.unscaledTime);
            if (root == null || root.panel == null) return;
            var r = Screen.safeArea;
            var tl = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(r.xMin, Screen.height - r.yMax));
            var br = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(r.xMax, Screen.height - r.yMin));
            safe.style.left = tl.x; safe.style.top = tl.y;
            safe.style.width = br.x - tl.x; safe.style.height = br.y - tl.y;
            root.EnableInClassList("compact-home", br.y - tl.y < 850);
            root.EnableInClassList("short-home", br.y - tl.y < 500);
            if (dirty && !fatal) { dirty = false; Guard(Refresh); }
            if (turnCue != null && Time.unscaledTime >= turnCueUntil) turnCue.style.display = DisplayStyle.None;
            if (fatal || suspended || input == null || playback != null || battleView == null) return;
            if (battleView.Battle.Phase == BattleSessionPhase.EnemyInput || battleView.Battle.Phase == BattleSessionPhase.AdvanceRequired)
                Guard(() => Handle(input.Advance(new EnemyPerception(
                    battleView.Battle.Units.Where(u => u.IsEligible && u.IsPlayerSquad).Select(u => u.Id),
                    battleView.Battle.Units.Where(u => u.IsEligible && u.IsEnemyControlled).Select(u => u.Id)))));
        }

        private void LateUpdate()
        {
            if (!fatal && surface != null && surface.panel != null && field != null)
                field.Layout(surface, root);
        }

        private void Refresh()
        {
            if (playback != null) return;
            menuView = menu.Read();
            root.EnableInClassList("player-experience-mode", !showDeveloperTools);
            if (legacyProfile && menuView.Phase == MissionFlowPhase.Selection) { OpenProfile(); menuView = menu.Read(); }
            if ((page == Page.Briefing || page == Page.Squad) && menuView.SelectedMissionId == null) page = Page.Home;
            bool offerOpen = page == Page.Collection && menuView.Phase == MissionFlowPhase.Selection && menu.Collection.Read().Pending != null;
            var scrollOffset = menuScroll != null && renderedPage == page && renderedUnit == inspectedUnit && renderedOffer == offerOpen ? menuScroll.scrollOffset : Vector2.zero;
            if (menuReturnOffset.HasValue)
            {
                scrollOffset = menuReturnOffset.Value;
                menuReturnOffset = null;
            }
            menuScroll = null;
            content.Clear(); surface = null; controls = null; pointer = -1;
            notice.text = menuView.Phase == MissionFlowPhase.Results ? menuView.Results.Claimed ? "Result and rewards saved." : "Battle finished. Review and save your result." : message;
            // Saved encounters may be inspected from other menus. The battlefield
            // renders only while deliberately resumed; browsing never replaces it.
            bool home = menuView.Phase != MissionFlowPhase.Results && page == Page.Home &&
                !(menuView.Phase == MissionFlowPhase.Battle && inBattle);
            bool resultsScreen = menuView.Phase == MissionFlowPhase.Results;
            bool browsing = menuView.Phase == MissionFlowPhase.Selection ||
                (menuView.Phase == MissionFlowPhase.Battle && !inBattle);
            bool campaignScreen = resultsScreen || page == Page.Settings || page == Page.Guide ||
                (browsing && (page == Page.Battles || page == Page.OtherModes || page == Page.Missions ||
                    page == Page.Briefing || page == Page.Squad || page == Page.Collection || page == Page.Completion));
            root.EnableInClassList("campaign-mode", campaignScreen);
            // Campaign overview has its own restrained hierarchy; mission briefing
            // and squad pages keep their existing presentation.
            root.EnableInClassList("campaign-overview-mode",
                browsing && page == Page.Battles);
            root.EnableInClassList("mission-path-mode",
                browsing && page == Page.Missions);
            root.EnableInClassList("mission-briefing-clarity-mode",
                menuView.Phase == MissionFlowPhase.Selection && page == Page.Briefing);
            root.EnableInClassList("results-mode", resultsScreen);
            root.EnableInClassList("unit-mode", browsing && (page == Page.Squad || page == Page.Collection));
            // Collection UI refinement is separate from Squad and the battle HUD.
            root.EnableInClassList("collection-clarity-mode",
                browsing && page == Page.Collection);
            // The remaining prototype-heavy menu screens use one consistent
            // compact portrait shell; combat and polished screens are excluded.
            root.EnableInClassList("support-menu-mode",
                resultsScreen || page == Page.Settings || page == Page.Guide ||
                (menuView.Phase == MissionFlowPhase.Selection && page == Page.Squad));
            root.EnableInClassList("briefing-mode", campaignScreen && page == Page.Briefing);
            root.EnableInClassList("home-mode", home);
            // Home, Campaigns, Missions and Units are sibling tabs in
            // one game. The backdrop is shared atmospheric chrome, not
            // campaign-specific artwork or a claimed canonical unit preview.
            bool mainTab = !resultsScreen && !home &&
                !(menuView.Phase == MissionFlowPhase.Battle && inBattle) &&
                Nav.IsPrimary(page) && (page != Page.Collection || inspectedUnit == null);
            root.EnableInClassList("primary-tab-mode", mainTab);
            bool ambientMenu = !resultsScreen && !home &&
                !(menuView.Phase == MissionFlowPhase.Battle && inBattle) &&
                (page == Page.Battles || page == Page.OtherModes || page == Page.Missions ||
                    page == Page.Briefing || page == Page.Squad ||
                    page == Page.Collection || page == Page.Settings || page == Page.Guide);
            root.EnableInClassList("ambient-menu-mode", ambientMenu);
            heading.style.display = DisplayStyle.None;
            homeBackdrop.style.display = home || ambientMenu ? DisplayStyle.Flex : DisplayStyle.None;
            root.EnableInClassList("native-screen-mode",
                !home && !(menuView.Phase == MissionFlowPhase.Battle && inBattle));
            root.EnableInClassList("battle-mode", menuView.Phase == MissionFlowPhase.Battle && inBattle);
            root.EnableInClassList("visual-hud-mode", menuView.Phase == MissionFlowPhase.Battle && inBattle);
            if (menuView.Phase == MissionFlowPhase.Battle && inBattle)
            {
                content.style.backgroundColor = Color.clear;
                input = menu.ResumeBattle(); battleView = input.Read();
                BuildBattle();
            }
            else
            {
                content.style.backgroundColor = ambientMenu ? Color.clear :
                    page == Page.Collection ? new Color(.063f, .094f, .078f)
                    : page == Page.Settings ? new Color(.068f, .077f, .077f)
                    : new Color(.045f, .075f, .071f);
                input = null; battleView = null; field.Hide();
                if (home)
                {
                    content.style.backgroundColor = Color.clear;
                    BuildHomeScreen();
                    return;
                }
                BuildMobilePageHeader(content, offerOpen);
                var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.AddToClassList("page-scroll");
                scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
                scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
                content.Add(scroll);
                if (menuView.Phase == MissionFlowPhase.Results) BuildResults(scroll);
                else if (page == Page.Settings) BuildSettings(scroll);
                else if (page == Page.Guide) BuildGuide(scroll);
                else if (page == Page.OtherModes) BuildOtherModes(scroll);
                else if (page == Page.Collection) BuildCollection(scroll);
                else if (page == Page.Briefing) BuildBriefing(scroll);
                else if (page == Page.Squad) BuildSquad(scroll);
                else if (page == Page.Missions) BuildMissionList(scroll);
                else if (page == Page.Completion) BuildCampaignCompletion(scroll);
                else BuildSelection(scroll);
                menuScroll = scroll; renderedPage = page; renderedUnit = inspectedUnit; renderedOffer = offerOpen;
                RestoreMenuScroll(scroll, scrollOffset);
                // Even nested briefing / squad screens retain a reliable way Home
                // or to another main tab; the fixed deploy dock remains functional.
                if (menuView.Phase != MissionFlowPhase.Results) BuildNavigation(content);
            }
        }

        private static void RestoreMenuScroll(ScrollView scroll, Vector2 offset)
        {
            if (offset == Vector2.zero) return;
            // A recreated UI Toolkit list has no scroll range until it lays
            // out. Restore only once both the content and viewport have sizes.
            void Apply()
            {
                if (!(scroll.contentViewport.layout.height > 0f) ||
                    !(scroll.contentContainer.layout.height > 0f)) return;
                scroll.contentViewport.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
                scroll.contentContainer.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
                scroll.scrollOffset = offset;
            }
            void OnGeometry(GeometryChangedEvent evt) => Apply();
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(OnGeometry);
            scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometry);
        }

        private string CampaignName(string id) => id == WorldFivePlayableSlice.CampaignId
            ? wildlifeStudy?"World Five · The Fractured Meridian":"World Five · Opening Prototype"
            : id==WorldFiveFinale.TransferCampaignId?"Next faction · Transfer study"
            : id == "fixture-starter" ? "Test campaign A" : "Test campaign B";

        private void ClaimCampaign(string id)
        {
            var claim=menu.ClaimCampaign(id);
            if(claim.Receipt.CampaignId==WorldFiveFinale.CompletionReceiptId)
                Navigate(Page.Completion);
            message = "Completion rewards collected. Your campaign progress is saved.";
        }

        private void ReviewCampaignClaim(string id)
        {
            if(wildlifeStudy&&id==WorldFivePlayableSlice.CampaignId)
                Navigate(Page.Completion);
            else ClaimCampaign(id);
        }

        // Dedicated screen rather than a popup. All ownership, counts and
        // claim state come from the durable profile, including after reload.
        private void BuildCampaignCompletion(VisualElement parent)
        {
            var campaign=menuView.Campaigns.SingleOrDefault(c=>c.CampaignId==WorldFivePlayableSlice.CampaignId);
            if(!wildlifeStudy||campaign==null||!campaign.IsComplete)
            {
                Text(parent,"Complete all 100 World Five missions to unlock this milestone.","detail");
                Button(parent,"Campaigns  ›",()=>Navigate(Page.Battles));
                return;
            }
            var hero=Card(parent,"result-summary");
            Text(hero,"WORLD FIVE · THE FRACTURED MERIDIAN","eyebrow");
            Text(hero,"The route endures","display-title");
            Text(hero,"CAMPAIGN COMPLETE","result-status");
            Text(hero,campaign.CompletedMissions+" / "+campaign.TotalMissions+" MISSIONS CLEARED","section");
            Meter(hero,campaign.CompletedMissions,campaign.TotalMissions);
            Text(hero,"The immediate Ashbound obstruction has been isolated. The Continuance has restored the local crossing and recovered the stranded. The wider mystery endures.","detail");

            var reward=Card(parent,"result-rewards");
            Text(reward,campaign.RewardsClaimed?"Rewards collected":"One-time completion rewards","section");
            var definition=catalog.Campaigns.Single(c=>c.Id==campaign.CampaignId);
            foreach(var grant in definition.CompletionRewards)
            {
                var row=Row(reward);Text(row,DisplayResourceName(grant.ResourceId),"detail");
                Text(row,"+"+grant.Amount,"reward-amount");
            }
            Text(reward,"WORLD FIVE APEX","eyebrow");
            Text(reward,menuView.Progress.Owns("fixture-a-5")?"Owned · Apex prototype":"Unlock the Apex prototype","section");
            Text(reward,"Gameplay placeholder · final lore-approved kit, identity and model pending.","hint");
            Text(reward,"NEXT FACTION","eyebrow");
            Text(reward,"Three standard units · playable transfer study","section");
            Text(reward,"A separate, provisional handoff encounter. The next world's canonical campaign and assets are not yet authored.","detail");
            if(!campaign.RewardsClaimed)
                Primary(reward,"Collect completion rewards",()=>ClaimCampaign(campaign.CampaignId));
            else
            {
                Text(reward,"SAVED · One-time rewards cannot be collected again.","result-assurance");
                var next=menuView.Missions.FirstOrDefault(m=>m.Definition.Id==WorldFiveFinale.TransferMissionId);
                if(next!=null&&next.Available)
                    Primary(reward,"Enter next faction study  ›",()=>SelectMission(WorldFiveFinale.TransferMissionId));
                Button(reward,"Review units  ›",()=>Navigate(Page.Collection));
            }
            Button(parent,"Return to campaigns  ›",()=>Navigate(Page.Battles));
        }

        private void BuildHomeScreen()
        {
            // A game lobby, not a web landing page. Preserve the approved sanctuary
            // art; a small functional HUD and mission-command dock frame the view.
            var masthead = new VisualElement();
            masthead.AddToClassList("home-masthead");
            masthead.AddToClassList("game-lobby-masthead");
            content.Add(masthead);
            var settingsShortcut = Button(masthead, "", () => Navigate(Page.Settings));
            settingsShortcut.AddToClassList("home-settings-shortcut");
            // Replace the low-resolution settings texture with a crisp, scalable glyph.
            if (settingsGearTexture == null)
                settingsGearTexture = FrontiersVisualPrimitives.CreateSettingsGear();
            var gearImage = new Image {
                image = settingsGearTexture,
                scaleMode = ScaleMode.ScaleToFit,
                pickingMode = PickingMode.Ignore
            };
            gearImage.AddToClassList("home-settings-graphic");
            settingsShortcut.Add(gearImage);
            Text(settingsShortcut, "Settings", "home-settings-label");
            settingsShortcut.tooltip = "Settings";
            var hud = Row(masthead);
            hud.AddToClassList("game-lobby-hud");
            Text(hud, "WORLD 05 · SANCTUARY", "game-lobby-hud-world");
            Text(hud, menuView.Progress.OwnedUnits.Count + " UNITS", "game-lobby-hud-roster");
            Text(masthead, "NINEFOLD", "home-wordmark");
            Text(masthead, "FRONTIERS", "home-submark");

            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("home-scroll");
            scroll.AddToClassList("game-lobby-scroll");
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            content.Add(scroll);
            scroll.contentContainer.style.flexGrow = 1;
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(evt =>
                scroll.contentContainer.style.minHeight = Mathf.Max(0, evt.newRect.height));
            var vista = new VisualElement { pickingMode = PickingMode.Ignore };
            vista.AddToClassList("home-vista");
            vista.AddToClassList("game-lobby-vista");
            scroll.Add(vista);
            // Subtle gameplay wayfinding, not a map location or invented emblem.
            Text(vista, "THE CONTINUANCE  /  WORLD FIVE", "game-lobby-scene-label").pickingMode = PickingMode.Ignore;

            var panel = new VisualElement();
            panel.AddToClassList("home-actions");
            panel.AddToClassList("game-lobby-dock");
            scroll.Add(panel);
            bool active = menuView.Phase == MissionFlowPhase.Battle;
            var next = menuView.NextCampaignMission;
            string claim = menuView.ClaimableCampaignId;
            string status = active ? "SAVED ENCOUNTER"
                : claim != null ? "COMPLETION REWARD"
                : next != null ? "NEXT DEPLOYMENT" : "READY FOR ORDERS";
            var header = Row(panel); header.AddToClassList("game-lobby-status-line");
            Text(header, "●", "game-lobby-signal");
            Text(header, status, "home-kicker");

            if (active && battleExitPrompt)
            {
                Text(panel, "End this battle?", "home-title").AddToClassList("game-lobby-title");
                Text(panel, "Your saved encounter will end as a defeat, with no battle rewards. Your units, unlocks and completed missions are kept. This cannot be undone.",
                    "home-summary").AddToClassList("game-lobby-description");
                var end = Button(panel, "END BATTLE · CHOOSE ANOTHER  ›", () => {
                    // Full transaction: terminal defeat, zero-reward receipt,
                    // return to selection. Never delete battle files or profiles.
                    menu.AbandonBattle();
                    input = null; inBattle = false; battleExitPrompt = false;
                    Navigate(Page.Home);
                    message = "Battle ended. Choose a campaign or Quick Battle.";
                });
                end.AddToClassList("game-lobby-danger");
                var keep = Button(panel, "KEEP SAVED BATTLE", () => battleExitPrompt = false);
                keep.AddToClassList("game-lobby-cancel");
                BuildNavigation(content);
                return;
            }

            // The standard first-run experience begins with the expanded
            // World Five route, not with engineering-fixture missions.
            // Existing battle/resume and unclaimed rewards always win.
            bool enterWorldFive = !active && claim == null && !wildlifeStudy;
            string headline = active ? "Return to battle"
                : claim != null ? "Rewards await"
                : enterWorldFive ? "Enter World Five"
                : next != null ? "Continue the journey" : "Choose your mission";
            string detail = active ? MissionName(menuView.Resume.MissionId) + " · Checkpoint saved"
                : claim != null ? CampaignName(claim) + " · Ready to claim"
                : enterWorldFive ? "The Fractured Meridian · Begin the World Five campaign."
                : next != null ? CampaignName(next.CampaignId) + " · " + MissionName(next.Definition.Id)
                : "Choose a campaign, or enter a quick encounter.";
            Text(panel, headline, "home-title").AddToClassList("game-lobby-title");
            Text(panel, detail, "home-summary").AddToClassList("game-lobby-description");
            if (worldFiveSlice)
                Text(panel, "PROTOTYPE CAMPAIGN · Separate save · Abstract units", "fixture-note");

            Button main;
            string actionLabel;
            if (active)
            {
                actionLabel = "RESUME BATTLE";
                main = Button(panel, "", () => { inBattle = true; message = "Battle resumed."; });
            }
            else if (claim != null)
            {
                actionLabel = "COLLECT REWARDS";
                main = Button(panel, "", () => ReviewCampaignClaim(claim));
            }
            else if (enterWorldFive)
            {
                actionLabel = "BEGIN WORLD FIVE CAMPAIGN";
                main = Button(panel, "", OpenWildlifeFromHome);
            }
            else if (next != null)
            {
                actionLabel = "VIEW NEXT MISSION";
                main = Button(panel, "", () => SelectMission(next.Definition.Id));
            }
            else
            {
                actionLabel = "EXPLORE CAMPAIGNS";
                main = Button(panel, "", () => Navigate(Page.Battles));
            }
            main.AddToClassList("home-primary");
            main.AddToClassList("game-lobby-primary");
            HomeIcon(main, "routes");
            Text(main, actionLabel, "game-lobby-primary-label");
            Text(main, "›", "game-lobby-primary-chevron");

            // The standard lobby shows one unmistakable next step. Optional
            // standalone tests and older saved profiles live under Settings >
            // Developer Tools and never compete with the campaign CTA.
            if (active)
            {
                var endBattle = Button(panel, "END SAVED BATTLE  ›",
                    () => battleExitPrompt = true);
                endBattle.AddToClassList("game-lobby-secondary");
            }
            if (!active && !wildlifeStudy)
            {
                var orientation = new VisualElement();
                orientation.AddToClassList("playtest-guide-panel");
                panel.Add(orientation);
                Text(orientation, "YOUR FIRST EXPEDITION", "eyebrow");
                Text(orientation, "Choose a mission, prepare your squad and enter the battlefield.", "detail");
                var guide = Button(orientation, "HOW TO PLAY  ›", OpenGuide);
                guide.AddToClassList("playtest-guide-link");
            }
            if (active)
                Text(panel, "You can browse the other tabs without ending your battle.",
                    "home-status").AddToClassList("game-lobby-assurance");
            else if (message != "Your progress saves automatically.")
                Text(panel, message, "home-status").AddToClassList("game-lobby-assurance");

            BuildNavigation(content);
        }

        private static void HomeIcon(VisualElement parent, string icon)
        {
            var image = new Image { image = Resources.Load<Texture2D>("Home/" + icon), pickingMode = PickingMode.Ignore };
            image.AddToClassList("home-icon"); parent.Add(image);
        }

        private void SelectMission(string id)
        {
            var view = menu.Read();
            if (view.SelectedMissionId != id)
            {
                menu.SelectMission(id); view = menu.Read();
                menu.SetSquad(view.Units.Where(u => u.EligibleForMission && !u.Definition.Roster.IsApex).Take(catalog.Missions[id].MaximumSquad).Select(u => u.Definition.Id));
            }
            var definition = catalog.Missions[id];
            briefingParent = Nav.BriefingParent(page, definition.IsCampaign,
                WorldFiveModeExpansion.IsModeMission(id));
            missionListReturnCampaign = page == Page.Missions ? selectedCampaign : null;
            missionListReturnWindow = missionWindow;
            missionListReturnOffset = menuScroll?.scrollOffset ?? Vector2.zero;
            modesReturnOffset = page == Page.OtherModes ? menuScroll?.scrollOffset : null;
            selectedCampaign = view.Missions.Single(m => m.Definition.Id == id).CampaignId;
            Navigate(Page.Briefing); message = "Review the objective, then choose your squad.";
        }

        private void BuildSelection(VisualElement parent)
        {
            // Present a clear next step without turning a fixture campaign list
            // into a collection of competing, oversized calls to action.
            // Top-level campaign title and atmospheric identity live in the
            // shared hero above the scroll; do not repeat a desktop page title.
            // Actual eligibility remains on each locked campaign card.
            Text(parent, "UNLOCK: 3 STANDARD UNITS / FACTION", "detail")
                .AddToClassList("campaign-overview-intro");
            bool readOnly = menuView.Phase == MissionFlowPhase.Battle;
            if (readOnly)
                Text(parent, "BATTLE SAVED · Browse freely. Finish or end your battle to launch missions or claim rewards.", "detail")
                    .AddToClassList("game-saved-ribbon");

            string recommendedId = menuView.ClaimableCampaignId
                ?? menuView.NextCampaignMission?.CampaignId
                ?? menuView.Campaigns.FirstOrDefault(c => c.CanEnter)?.CampaignId;

            foreach (var c in menuView.Campaigns)
            {
                string id = c.CampaignId;
                // Legacy/transfer exercises remain in their original save
                // profiles but are not presented as launched world campaigns.
                if (wildlifeStudy && !showDeveloperTools &&
                    id != WorldFivePlayableSlice.CampaignId) continue;
                var missions = catalog.Campaigns.Single(x => x.Id == id).Missions
                    .Select(node => menuView.Missions.Single(m => m.Definition.Id == node.MissionId)).ToArray();
                var next = missions.FirstOrDefault(m => m.Available && !m.IsReplay);
                bool featured = !readOnly && c.CanEnter && id == recommendedId;
                int ownedStandards = missions.Length > 0 ? Math.Min(3, missions[0].OwnedFactionStandards) : 0;

                var card = Card(parent, "campaign-panel");
                card.AddToClassList("campaign-choice");
                card.EnableInClassList("locked-card", !c.CanEnter);
                card.EnableInClassList("campaign-choice-featured", featured);
                card.EnableInClassList("campaign-choice-locked", !c.CanEnter);
                // The approved World Five sanctuary is only used on the
                // World Five slice card, never as false fixture-faction art.
                card.EnableInClassList("shell-worldfive-campaign", id == WorldFivePlayableSlice.CampaignId);
                FrontiersVisualPrimitives.CampaignArt(card, id, c.CompletedMissions, c.TotalMissions, !c.CanEnter);

                string status = !c.CanEnter ? "LOCKED"
                    : c.IsComplete ? c.RewardsClaimed ? "COMPLETED" : "REWARDS READY"
                    : c.CompletedMissions > 0 ? "IN PROGRESS" : "READY TO BEGIN";
                Text(card, status, "campaign-status").AddToClassList("campaign-choice-status");
                Text(card, CampaignName(id), "campaign-name").AddToClassList("campaign-choice-name");
                Text(card, c.CompletedMissions + " / " + c.TotalMissions + " CLEARED", "detail")
                    .AddToClassList("campaign-choice-progress");
                Meter(card, c.CompletedMissions, c.TotalMissions);

                if (!c.CanEnter)
                {
                    // A locked campaign still permits a read-only mission preview;
                    // ownership and Apex restrictions remain enforced by the core.
                    Text(card, ownedStandards + " / 3 standard units · Unlock more in Units.", "lock-reason")
                        .AddToClassList("campaign-choice-lock");
                    var preview = Button(card, "Preview missions  ›", () => { selectedCampaign = id; Navigate(Page.Missions); });
                    preview.AddToClassList("campaign-choice-secondary");
                    continue;
                }

                if (c.IsComplete && !c.RewardsClaimed)
                {
                    var claim = Button(card, "Review rewards  ›", () => ReviewCampaignClaim(id), !readOnly);
                    claim.AddToClassList("campaign-choice-action");
                    if (featured) claim.AddToClassList("primary");
                }
                else if (next != null)
                {
                    Text(card, "NEXT · " + MissionName(next.Definition.Id), "next-mission-label")
                        .AddToClassList("campaign-choice-next");
                    string nextId = next.Definition.Id;
                    var proceed = Button(card, "Continue campaign  ›", () => SelectMission(nextId), !readOnly);
                    proceed.AddToClassList("campaign-choice-action");
                    if (featured) proceed.AddToClassList("primary");
                }
                else if (c.IsComplete)
                {
                    Text(card, "All missions cleared · Replays available", "hint")
                        .AddToClassList("campaign-choice-next");
                    if(wildlifeStudy&&id==WorldFivePlayableSlice.CampaignId)
                        Button(card,"Campaign completion  ›",()=>Navigate(Page.Completion),!readOnly);
                }

                // This remains available even when a completion reward is waiting,
                // but it is visually secondary to the current recommended action.
                var viewAll = Button(card,
                    c.IsComplete && c.RewardsClaimed ? "Replay missions  ›" : "View all missions  ›",
                    () => { selectedCampaign = id; Navigate(Page.Missions); });
                viewAll.AddToClassList("campaign-choice-secondary");
            }
            if (showDeveloperTools)
                Text(parent, "DEVELOPMENT · Other test profiles are available in Settings.", "fixture-note")
                    .AddToClassList("campaign-overview-footnote");
        }

        private void BuildMissionList(VisualElement parent)
        {
            // A compact, legible path from the campaign overview to one briefing.
            // Campaign order and availability continue to come from the core.
            Text(parent, CampaignName(selectedCampaign), "display-title").AddToClassList("mission-path-title");
            var progress = menuView.Campaigns.Single(c => c.CampaignId == selectedCampaign);
            bool readOnly = menuView.Phase == MissionFlowPhase.Battle;
            if (readOnly)
                Text(parent, "BATTLE SAVED · Mission launches are paused until this encounter ends.", "detail")
                    .AddToClassList("game-saved-ribbon");
            Text(parent, progress.CompletedMissions + " / " + progress.TotalMissions + " CLEARED", "detail")
                .AddToClassList("mission-path-progress");
            Meter(parent, progress.CompletedMissions, progress.TotalMissions);

            var authored = catalog.Campaigns.Single(c => c.Id == selectedCampaign);
            string nextId = authored.Missions.Select(n => menuView.Missions.Single(m => m.Definition.Id == n.MissionId))
                .FirstOrDefault(m => m.Available && !m.IsReplay)?.Definition.Id;
            // Long campaigns keep a ten-mission route segment on screen,
            // opening at the next uncleared mission. All prior and future
            // segments remain inspectable; no changes to eligibility.
            int total=authored.Missions.Count;
            int start=0,end=total;
            if(total>20)
            {
                int current=nextId==null?total-1:Array.FindIndex(authored.Missions.ToArray(),m=>m.MissionId==nextId);
                int currentWindow=Math.Max(0,current)/10;
                if(missionWindow<0)missionWindow=currentWindow;
                missionWindow=Math.Max(0,Math.Min((total-1)/10,missionWindow));
                start=missionWindow*10;end=Math.Min(total,start+10);
                var controls=Row(parent);
                var previous=Button(controls,"‹",()=>{missionWindow--;menuScroll=null;dirty=true;},start>0);
                previous.tooltip="Previous ten missions";
                Text(controls,"MISSIONS "+(start+1)+"–"+end,"section");
                var next=Button(controls,"›",()=>{missionWindow++;menuScroll=null;dirty=true;},end<total);
                next.tooltip="Next ten missions";
                if(missionWindow!=currentWindow)
                {
                    var currentButton=Button(parent,"Current mission segment  ›",()=>{missionWindow=currentWindow;menuScroll=null;dirty=true;});
                    currentButton.AddToClassList("mission-path-action");
                }
            }
            int number = start;
            foreach (var node in authored.Missions.Skip(start).Take(end-start))
            {
                var mission = menuView.Missions.Single(m => m.Definition.Id == node.MissionId);
                string missionId = mission.Definition.Id;
                bool highlighted = missionId == nextId;
                var card = Card(parent, "mission-entry");
                card.AddToClassList("mission-path-card");
                card.EnableInClassList("locked-card", !mission.Available);
                card.EnableInClassList("mission-path-current", highlighted);
                card.EnableInClassList("mission-path-locked", !mission.Available);
                var heading = Row(card); heading.AddToClassList("mission-heading");
                // A navigational route marker replaces the oversized text-only
                // mission number; pin state is derived from authoritative progress.
                number++;
                var pin = new VisualElement { pickingMode = PickingMode.Ignore };
                pin.AddToClassList("vmp-route-pin");
                pin.EnableInClassList("vmp-route-cleared", mission.IsReplay);
                pin.EnableInClassList("vmp-route-locked", !mission.Available);
                pin.EnableInClassList("vmp-route-current", highlighted);
                heading.Add(pin);
                Text(pin, mission.IsReplay ? "✓" : number.ToString("00"), "vmp-route-number");
                var identity = new VisualElement(); identity.AddToClassList("mission-identity"); heading.Add(identity);
                Text(identity, !mission.Available ? "LOCKED" : mission.IsReplay ? "CLEARED · REPLAY"
                    : highlighted ? "UP NEXT" : "AVAILABLE", "campaign-status").AddToClassList("mission-path-status");
                Text(identity, MissionName(missionId), "section").AddToClassList("mission-path-name");
                if(mission.Available && WorldFiveRouteRecovery.TryGet(missionId,out var chapter))
                    Text(identity,chapter.Title,"detail");
                if (mission.Definition.Encounter == EncounterKind.WorldCollision)
                    Text(identity, "WORLD COLLISION", "eyebrow").AddToClassList("vmp-world-collision");
                if (!mission.Available)
                {
                    string reason = mission.FactionRosterLocked
                        ? "Requires 3 standard faction units (" + mission.OwnedFactionStandards + " / 3 owned)."
                        : mission.MissingPrerequisites.Count > 0
                            ? "First complete: " + string.Join(", ", mission.MissingPrerequisites.Select(MissionName))
                            : "This mission is currently unavailable.";
                    Text(card, reason, "lock-reason").AddToClassList("mission-path-lock");
                    // Locked missions remain visible, never selectable or launchable.
                    continue;
                }

                if (highlighted)
                {
                    // Show the real authored battlefield layout only on the next
                    // mission, avoiding heavyweight mini-maps for 100+ entries.
                    var scout = new VisualElement { pickingMode = PickingMode.Ignore };
                    scout.AddToClassList("vmp-next-scout");
                    card.Add(scout);
                    Text(scout, "FIELD SCOUT", "eyebrow").AddToClassList("vmp-scout-label");
                    BuildMapPreview(scout, catalog.Missions[missionId], true);
                    Text(scout, Description(missionId), "detail").AddToClassList("vmp-scout-objective");
                }
                var choose = Button(card, mission.IsReplay ? "Review replay  ›" : "View briefing  ›",
                    () => SelectMission(missionId), !readOnly);
                choose.AddToClassList("mission-path-action");
                if (highlighted) choose.AddToClassList("primary");
            }
            Text(parent, "PLAYTEST · Missions and maps are temporary content.", "fixture-note")
                .AddToClassList("mission-path-footnote");
        }

        private void PreparationHeader(VisualElement parent, bool squad)
        {
            Text(parent, squad ? "STEP 2 OF 2 · SQUAD" : "STEP 1 OF 2 · BRIEFING", "step-label");
            Text(parent, MissionName(menuView.SelectedMissionId), "display-title");
        }

        private void BuildBriefing(VisualElement parent)
        {
            var definition = catalog.Missions[menuView.SelectedMissionId];
            // Present what the player is about to do before any secondary detail.
            PreparationHeader(parent, false);
            if (definition.Encounter == EncounterKind.WorldCollision)
                Text(parent, "WORLD COLLISION", "eyebrow").AddToClassList("vmp-world-collision");
            var mission = menuView.Missions.Single(m => m.Definition.Id == definition.Id);
            if (mission.IsReplay)
                Text(parent, "REPLAY · COMPLETED MISSION", "eyebrow")
                    .AddToClassList("mission-brief-context");

            if(WorldFiveModeExpansion.TryGetAny(definition.Id,out var modeStage))
            {
                var narrative=Card(parent,"briefing-objective");
                Text(narrative,modeStage.Mode==FrontierMode.Horde?"HORDE":
                    modeStage.Mode==FrontierMode.Pathweave?"PATHWEAVE":"WORLD COLLISION","eyebrow");
                Text(narrative,modeStage.Name,"section");
                Text(narrative,modeStage.Briefing,"detail");
                Text(narrative,"PLAYTEST MODE · Tactical rules are active; visuals and story remain in development.","hint");
                Text(narrative,modeStage.Mode==FrontierMode.Horde
                    ? "PLAY STYLE · Defend through six waves; reposition and preserve your resources between reinforcements."
                    : modeStage.Mode==FrontierMode.Pathweave
                        ? "PLAY STYLE · Your route decisions persist in this profile and change later mission availability."
                        : "PLAY STYLE · Coordinate a larger squad across multiple objectives and separated fronts.","detail");
            }
            if(WorldFiveRouteRecovery.TryGet(definition.Id,out var chapter))
            {
                var narrative=Card(parent,"briefing-objective");
                Text(narrative,chapter.Act,"eyebrow");
                Text(narrative,chapter.Title,"section");
                Text(narrative,chapter.Briefing,"detail");
            }
            if (actOneStudy && definition.Id == WorldFiveStorySequence.FirstCampaignMissionId)
            {
                var narrative = Card(parent, "briefing-objective");
                Text(narrative, "ACT ONE · FIRST CONTACT", "eyebrow");
                Text(narrative, "The crossing failed from the wrong side. The damage was deliberate. " +
                    "A Continuance team has sighted unfamiliar Avarin with empty companion harnesses. " +
                    "Secure the crossing and identify the attackers.", "detail");
                Text(narrative, "NEW THREAT · ASHBOUND", "hint");
            }
            var objective = Card(parent, "briefing-objective");
            objective.AddToClassList("mission-brief-objective");
            Text(objective, "OBJECTIVE", "eyebrow").AddToClassList("mission-brief-overline");
            Text(objective, Description(definition.Id), "detail").AddToClassList("mission-brief-description");

            // Read-only encounter identity comes from the authored spawn
            // UnitIds. Never infer an Avarin/Ashbound role from an actor name.
            var threatGroups=definition.Actors
                .Select(a => {
                    WorldFiveAshboundThreatReadout.TryGet(a.UnitId,out var threat);
                    return threat;
                })
                .Where(threat=>threat!=null)
                .GroupBy(threat=>threat.TemplateId)
                .ToArray();
            if(threatGroups.Length>0)
            {
                var enemyCard=Card(parent,"briefing-objective");
                enemyCard.AddToClassList("ashbound-briefing-threats");
                Text(enemyCard,"KNOWN HOSTILES · ASHBOUND","eyebrow");
                foreach(var group in threatGroups)
                {
                    var threat=group.First();
                    var entry=Row(enemyCard);
                    entry.AddToClassList("ashbound-briefing-entry");
                    Text(entry,group.Count()+" × "+threat.Name,"ashbound-threat-name");
                    Text(entry,threat.Role,"ashbound-threat-role");
                }
                Text(enemyCard,
                    "Read these as tactical roles, not guaranteed attack plans. " +
                    "Tap an enemy during battle to inspect its current health, armor, range and effects.",
                    "hint");
            }

            var terrain = Card(parent, "briefing-terrain");
            terrain.AddToClassList("mission-brief-terrain");
            BuildMapPreview(terrain, definition);

            var rewards = Card(parent);
            rewards.AddToClassList("mission-brief-rewards");
            Text(rewards, mission.IsReplay ? "Replay rewards" : "Victory rewards", "section")
                .AddToClassList("mission-brief-reward-title");
            if (mission.VictoryRewards.Count == 0)
                Text(rewards, "No resource rewards for this mission.", "hint").AddToClassList("mission-brief-reward-note");
            foreach (var grant in mission.VictoryRewards)
            {
                var line = Row(rewards); line.AddToClassList("briefing-reward");
                Text(line, DisplayResourceName(grant.ResourceId), "reward-name");
                Text(line, "+" + grant.Amount, "reward-amount");
            }
            Text(rewards, "Awarded after victory", "hint")
                .AddToClassList("mission-brief-reward-note");

            // Continue remains fixed outside the scroll area. No mission starts,
            // rewards transfer, or squad draft changes on mere briefing view.
            var dock = Card(content, "deploy-dock");
            dock.AddToClassList("mission-brief-dock");
            var deploymentStats = Row(dock);
            deploymentStats.AddToClassList("vmp-deploy-facts");
            FrontiersVisualPrimitives.HudChip(deploymentStats, definition.MinimumSquad + "–" + definition.MaximumSquad, "UNITS");
            FrontiersVisualPrimitives.HudChip(deploymentStats, definition.IsCampaign ? "FACTION" : "MIXED", "SQUAD");
            FrontiersVisualPrimitives.HudChip(deploymentStats, "NONE", "TIMER");
            var chooseSquad = Primary(dock, "CHOOSE SQUAD  ›", () => Navigate(Page.Squad));
            chooseSquad.AddToClassList("mission-brief-next");
        }

        private void BuildSquad(VisualElement parent)
        {
            var definition = catalog.Missions[menuView.SelectedMissionId];
            PreparationHeader(parent, true);
            Text(parent, "Prepare your squad", "display-title");
            Text(parent, "Select " + definition.MinimumSquad + "–" + definition.MaximumSquad + " units · one Apex maximum", "detail");
            var squadHelp=Button(parent,
                showSquadHelp?"HIDE SQUAD TIPS  −":"HOW TO SELECT UNITS  +",
                ()=>showSquadHelp=!showSquadHelp);
            squadHelp.AddToClassList("squad-help-toggle-223");
            if(showSquadHelp)
            {
                var guidance=Card(parent,"squad-guidance-223");
                Text(guidance,"Tap a unit to add or remove it. Locked units must be unlocked in Units.","detail");
                Text(guidance,"You can inspect a unit's stats without changing your selected squad.","hint");
            }
            bool hasApex = menuView.Units.Any(x => menuView.Squad.Contains(x.Definition.Id) && x.Definition.Roster.IsApex);
            var summary = Card(parent, "team-summary");
            Text(summary, "YOUR TEAM · " + menuView.Squad.Count + " / " + definition.MaximumSquad, "eyebrow");
            Text(summary, menuView.Squad.Count == 0 ? "No units selected" : string.Join("  •  ", menuView.Squad.Select(DisplayUnitName)), "section");
            Text(summary, (hasApex ? "1 / 1 Apex selected" : "0 / 1 Apex selected") + " · " + (definition.FactionId == null ? "Mixed factions allowed" : "This campaign's faction only"), "hint");
            foreach (var u in menuView.Units.Where(u => definition.FactionId == null || u.Definition.Roster.FactionId == definition.FactionId))
            {
                string id = u.Definition.Id; bool selected = menuView.Squad.Contains(id);
                string blocked = !u.Owned ? "LOCKED · unlock in collection" : u.Definition.Roster.IsApex && hasApex ? "ONE APEX LIMIT · remove your selected Apex" : menuView.Squad.Count >= definition.MaximumSquad ? "SQUAD FULL · remove a unit first" : null;
                bool canAdd = u.EligibleForMission && (selected || blocked == null);
                var entry = Card(parent, "roster-entry");
                var tile = Button(entry, "", () => {
                    var squad = menu.Read().Squad.ToList(); if (!squad.Remove(id)) squad.Add(id); menu.SetSquad(squad);
                }, canAdd);
                tile.AddToClassList("squad-card"); tile.EnableInClassList("selected", selected);
                var row = Row(tile); UnitBadge(row, id, u.Definition.Roster.IsApex);
                var identity = new VisualElement(); identity.AddToClassList("unit-identity"); row.Add(identity);
                Text(identity, DisplayUnitName(id), "section");
                Text(identity, (u.Definition.Roster.IsApex ? "APEX" : "STANDARD") + " · Rank " + u.Rank, "eyebrow");
                Text(tile, "Health " + u.Health + " • Armor " + u.Armor, "detail");
                var attack = u.Abilities.Single(a => a.Slot == AbilitySlot.NormalAttack).Effect;
                Text(tile, "Move " + u.Movement + " • Initiative " + u.Initiative + " • Range " + attack.Range, "hint");
                Text(tile, selected ? "SELECTED · tap to remove" : blocked ?? "+ ADD TO SQUAD", "tile-state");
                Button(entry, squadInspection == id ? "Close unit details" : "Inspect stats & abilities", () => squadInspection = squadInspection == id ? null : id).AddToClassList("inspect-button");
                if (squadInspection == id) { BuildUnitStats(entry, u); BuildAbilityKit(entry, u); }
            }
            string plan = menuView.PlanId;
            var deploy = Card(content, "deploy-dock");
            Text(deploy, menuView.CanStart
                ? "READY  ·  " + menuView.Squad.Count + " / " + definition.MaximumSquad + " selected"
                : "SQUAD INCOMPLETE  ·  Choose " + definition.MinimumSquad + "–" + definition.MaximumSquad + " eligible units", "hint");
            Primary(deploy, "Deploy squad  ›", () => { input = menu.Start(plan); inBattle = true; message = "Tap ground to preview a move. Select an ability to find targets."; }, menuView.CanStart);
        }

        // Empty until approved unit-to-tag metadata is provided. No class,
        // faction or stat heuristics infer hints.
        [Serializable]
        public sealed class UnitTagEntry
        {
            public string UnitId;
            public UnitPreviewTag Tags;
        }
        [SerializeField] private UnitTagEntry[] approvedUnitPreviewTags =
            Array.Empty<UnitTagEntry>();

        private void BuildUnitPreviewTags(VisualElement parent, string unitId)
        {
            if (approvedUnitPreviewTags == null || string.IsNullOrEmpty(unitId)) return;
            var entry = approvedUnitPreviewTags.FirstOrDefault(x =>
                x != null && x.UnitId == unitId);
            if (entry == null) return;
            var hints = UnitPreviewTagPresentation.Get(entry.Tags);
            if (hints.Count == 0) return;
            var strip = Row(parent);
            strip.AddToClassList("unit-preview-tag-strip");
            foreach (var hint in hints)
            {
                var label = Text(strip, hint.Label, "hint");
                label.AddToClassList("unit-preview-tag");
                label.AddToClassList("unit-preview-tag-" + hint.IconKey);
                label.tooltip = hint.Label + " · optional playstyle hint";
            }
        }

        private void BuildCollection(VisualElement parent)
        {
            var view = menu.Collection.Read();
            var units = view.Factions.SelectMany(f => f.Units).ToArray();
            bool readOnly = menuView.Phase == MissionFlowPhase.Battle;
            var selected = units.FirstOrDefault(u => u.Unit.Definition.Id == inspectedUnit);
            if (readOnly)
                Text(parent, "BATTLE SAVED · Unit inspection is available. Unlocks and upgrades resume after this battle.", "detail")
                    .AddToClassList("game-saved-ribbon");

            if (selected == null)
            {
                inspectedUnit = null;
                collectionDetailsExpanded = false;
                // The tab hero owns the page title; keep the useful count
                // and native touch filters directly above roster content.
                Text(parent, units.Count(u => u.Unit.Owned) + " of " + units.Length + " unlocked", "detail")
                    .AddToClassList("collection-overview-summary");

                var filters = Row(parent); filters.AddToClassList("collection-filters");
                CollectionFilterButton(filters, "All", CollectionFilter.All);
                CollectionFilterButton(filters, "Owned", CollectionFilter.Owned);
                CollectionFilterButton(filters, "Locked", CollectionFilter.Locked);
                BuildCollectionRoster(parent, view);
                Text(parent, "PLAYTEST · Unit badges and faction labels are temporary.", "fixture-note")
                    .AddToClassList("collection-footnote");
                return;
            }

            // Confirmation is intentionally separate from inspection. No resources
            // are consumed until the player explicitly confirms the pending offer.
            if (view.Pending != null)
            {
                var p = view.Pending;
                var confirmation = Card(parent, "confirmation");
                confirmation.AddToClassList("collection-confirmation");
                Text(confirmation, "REVIEW CHANGE", "eyebrow").AddToClassList("collection-overline");
                Text(confirmation, DisplayUnitName(p.UnitId), "display-title").AddToClassList("collection-page-title");
                Text(confirmation, p.Operation == CollectionOperation.Unlock ? "Unlock this unit"
                    : p.Operation == CollectionOperation.Advance ? "Advance this unit's rank"
                    : "Adjust this unit's stats", "detail").AddToClassList("collection-overview-summary");
                Text(confirmation, "BEFORE  →  AFTER", "eyebrow").AddToClassList("collection-overline");
                var comparison = Row(confirmation); comparison.AddToClassList("stat-row");
                Stat(comparison, "HEALTH", p.Before.Health + " → " + p.After.Health);
                Stat(comparison, "ARMOR", p.Before.Armor + " → " + p.After.Armor);
                Stat(comparison, "INITIATIVE", p.Before.Initiative + " → " + p.After.Initiative);
                Stat(comparison, "MOVEMENT", p.Before.Movement + " → " + p.After.Movement);
                Stat(comparison, "RANK", p.RankBefore + " → " + p.RankAfter);
                foreach (var after in p.After.Abilities.Where(a => a.Effect != null && a.Effect.HasHealthEffect))
                {
                    var before = p.Before.Abilities.Single(a => a.Slot == after.Slot);
                    Stat(comparison, AbilityName(after.Slot).ToUpperInvariant() + " POWER",
                        before.Effect.Amount + " → " + after.Effect.Amount);
                }
                Text(confirmation, p.ResourceId == null ? "No fragment cost"
                    : "Spend " + p.Cost + " fragments · " + p.Balance + " → " + (p.Balance - p.Cost) + " remaining",
                    "preview").AddToClassList("collection-confirm-cost");
                Text(confirmation, "Your change is saved across all game modes after confirmation.", "hint")
                    .AddToClassList("collection-confirm-note");
                if (!p.CanConfirm)
                    Text(confirmation, CollectionReason(p), "lock-reason").AddToClassList("collection-detail-reason");
                var confirm = Primary(confirmation, "CONFIRM & SAVE", () => {
                    menu.Collection.Confirm(p.Id);
                    message = "Unit updated. Changes apply across modes.";
                }, p.CanConfirm);
                confirm.AddToClassList("collection-primary");
                var cancel = Button(confirmation, "Cancel", () => menu.Collection.Cancel());
                cancel.AddToClassList("collection-secondary");
                return;
            }

            // Dedicated profile opens from the Collection roster. Existing
            // progress/upgrade actions remain connected to the same core flow.
            var profileHeader = Row(parent);
            profileHeader.AddToClassList("unit-profile-header");
            Text(profileHeader, "UNIT PROFILE", "eyebrow")
                .AddToClassList("unit-profile-overline");

            var viewer = Card(parent, "unit-profile-viewer");
            viewer.AddToClassList("unit-profile-viewer-card");
            Text(viewer, "3D MODEL VIEWER", "eyebrow");
            // Intentionally leave the approved model render/rotation pipeline
            // to its owner; avoid showing an unrelated generic 3D creature.
            FrontiersVisualPrimitives.UnitPreview(viewer, inspectedUnit,
                selected.Unit.Definition.Roster.IsApex, selected.Unit.Owned);
            var interactiveSource = FrontiersPreviewRegistry.Source as IFrontiersInteractivePreviewSource;
            if (interactiveSource != null)
            {
                var controls = Row(viewer);
                controls.AddToClassList("unit-profile-orbit-controls");
                Button(controls, "↶ Rotate", () => interactiveSource.RotateUnitPreview(inspectedUnit, -22.5f));
                Button(controls, "Rotate ↷", () => interactiveSource.RotateUnitPreview(inspectedUnit, 22.5f));
                Button(controls, "− Zoom", () => interactiveSource.ZoomUnitPreview(inspectedUnit, -0.12f));
                Button(controls, "+ Zoom", () => interactiveSource.ZoomUnitPreview(inspectedUnit, 0.12f));
                Text(viewer, "Use the controls to inspect the in-game model.", "hint")
                    .AddToClassList("unit-profile-viewer-note");
            }
            else
            {
                Text(viewer, "3D orbit controls will appear when a compatible model preview is connected.",
                    "hint").AddToClassList("unit-profile-viewer-note");
            }

            var detail = Card(parent, "unit-detail");
            detail.AddToClassList("collection-detail-card");
            var identity = Row(detail); identity.AddToClassList("collection-detail-identity");
            // The preview now serves as the unit's visual identity. Avoid
            // repeating an oversized prototype ID badge beneath the render.
            var copy = new VisualElement(); copy.AddToClassList("collection-detail-copy"); identity.Add(copy);
            Text(copy, selected.Unit.Definition.Roster.IsApex ? "APEX UNIT" : "STANDARD UNIT", "eyebrow")
                .AddToClassList("collection-overline");
            Text(copy, DisplayUnitName(inspectedUnit), "display-title").AddToClassList("collection-detail-title");
            BuildUnitPreviewTags(copy, inspectedUnit);
            Text(copy, selected.Unit.Owned ? "UNLOCKED · RANK " + selected.Unit.Rank : "LOCKED", "detail")
                .AddToClassList("collection-detail-status");

            var offer = selected.Unit.Owned ? selected.Advance : selected.Unlock;
            if (offer.Block != CollectionBlock.MaximumRank)
            {
                Text(detail, selected.Fragments + " / " + offer.Cost + " fragments · "
                    + (selected.Unit.Owned ? "Next rank" : "To unlock"), "detail")
                    .AddToClassList("collection-fragments");
                Meter(detail, selected.Fragments, Math.Max(1, offer.Cost));
            }
            else
                Text(detail, "Maximum test rank · " + selected.Fragments + " fragments held", "detail")
                    .AddToClassList("collection-fragments");

            Text(detail, offer.CanConfirm
                ? selected.Unit.Owned ? "Ready to advance" : "Ready to unlock"
                : CollectionReason(offer), "hint").AddToClassList("collection-detail-reason");

            var operation = selected.Unit.Owned ? CollectionOperation.Advance : CollectionOperation.Unlock;
            if (offer.Block != CollectionBlock.MaximumRank)
            {
                var upgrade = Button(detail, (selected.Unit.Owned ? "Advance unit" : "Unlock unit")
                    + " · " + offer.Cost + " fragments",
                    () => menu.Collection.Preview(operation, inspectedUnit), offer.CanConfirm);
                upgrade.AddToClassList("collection-primary");
            }
            if (selected.Unit.Owned && selected.Customizations.Any(o => o.Id == "fixture-health"))
            {
                var adjust = Button(detail, selected.Unit.CustomizationId == null
                    ? "Adjust health / armor" : "Reset stat adjustment",
                    () => menu.Collection.Preview(CollectionOperation.Customize, inspectedUnit,
                        selected.Unit.CustomizationId == null ? "fixture-health" : null), !readOnly);
                adjust.AddToClassList("collection-secondary");
            }

            // The full six-stat comparison and four-slot ability kit remain
            // accessible, but are not dumped on players by default.
            var glance = Row(detail); glance.AddToClassList("vif-unit-glance");
            FrontiersVisualPrimitives.HudChip(glance, selected.Unit.Health.ToString(), "HP");
            FrontiersVisualPrimitives.HudChip(glance, selected.Unit.Armor.ToString(), "ARMOR");
            FrontiersVisualPrimitives.HudChip(glance, selected.Unit.Movement.ToString("0.##"), "MOVE");
            var expand = Button(detail, collectionDetailsExpanded ? "Hide stats & abilities  ‹"
                : "View stats & abilities  ›", () => collectionDetailsExpanded = !collectionDetailsExpanded);
            expand.AddToClassList("collection-secondary");
            if (collectionDetailsExpanded)
            {
                var extended = new VisualElement(); extended.AddToClassList("collection-expanded"); detail.Add(extended);
                BuildUnitStats(extended, selected.Unit);
                BuildAbilityKit(extended, selected.Unit);
            }
            var equipment = Card(parent, "unit-profile-equipment");
            equipment.AddToClassList("unit-profile-secondary");
            Text(equipment, "RARE EQUIPMENT", "section");
            Text(equipment, "One equipped item per unit · No launch items assigned yet.", "detail");
            Text(equipment, "Future named items will be limited by each unit's anatomy and lore, with visible model attachments.",
                "hint");

            var lore = Card(parent, "unit-profile-lore");
            lore.AddToClassList("unit-profile-secondary");
            Text(lore, "UNIT LORE", "section");
            Text(lore, "Canonical biography pending approved unit-specific lore integration.",
                "hint");
                        Text(parent, "PLAYTEST · Unit badges and stats are provisional.", "fixture-note")
                .AddToClassList("collection-footnote");
        }

        private void CollectionFilterButton(VisualElement parent, string title, CollectionFilter filter)
        {
            var button = Button(parent, title, () => {
                // Prevent retaining an out-of-range scroll position after
                // filtering down to fewer units.
                collectionFilter = filter;
                menuScroll = null;
            });
            button.AddToClassList("collection-filter");
            button.EnableInClassList("selected", collectionFilter == filter);
        }

        private void BuildCollectionRoster(VisualElement parent, CollectionView view)
        {
            bool anyVisible = false;
            foreach (var faction in view.Factions)
            {
                var filtered = faction.Units.Where(u => collectionFilter == CollectionFilter.All
                    || (collectionFilter == CollectionFilter.Owned && u.Unit.Owned)
                    || (collectionFilter == CollectionFilter.Locked && !u.Unit.Owned)).ToArray();
                if (filtered.Length == 0) continue;
                anyVisible = true;
                Text(parent, faction.Id == "fixture-a" ? "Test faction A" : "Test faction B", "section")
                    .AddToClassList("collection-faction-title");
                foreach (var entry in filtered)
                {
                    string id = entry.Unit.Definition.Id;
                    var tile = Button(parent, "", () => {
                        menu.Collection.Cancel();
                        rosterReturnOffset = menuScroll?.scrollOffset;
                        inspectedUnit = id;
                        collectionDetailsExpanded = false;
                    });
                    tile.AddToClassList("collection-roster-entry");
                    tile.AddToClassList("vif-roster-tile");
                    tile.tooltip = DisplayUnitName(id) + (entry.Unit.Owned ? " · Unlocked" : " · Locked");
                    var line = Row(tile); line.AddToClassList("collection-roster-row");
                    FrontiersVisualPrimitives.UnitPortrait(line, id,
                        entry.Unit.Definition.Roster.IsApex, entry.Unit.Owned);
                    var identity = new VisualElement(); identity.AddToClassList("collection-roster-copy"); line.Add(identity);
                    Text(identity, DisplayUnitName(id), "section").AddToClassList("collection-roster-title");
                    Text(identity, entry.Unit.Owned ? "RANK " + entry.Unit.Rank : "LOCKED", "detail")
                        .AddToClassList("collection-roster-state");
                    var offer = entry.Unit.Owned ? entry.Advance : entry.Unlock;
                    if (offer.Block == CollectionBlock.MaximumRank)
                    {
                        Text(identity, "MAX RANK", "hint").AddToClassList("collection-roster-fragments");
                    }
                    else
                    {
                        // Resource quantity and visual meter reflect the existing
                        // core offer; this never changes balance or eligibility.
                        var progress = Row(identity); progress.AddToClassList("vif-roster-resource");
                        Text(progress, entry.Fragments + " / " + offer.Cost, "hint")
                            .AddToClassList("collection-roster-fragments");
                        if (offer.CanConfirm)
                            Text(progress, "READY", "hint").AddToClassList("vif-roster-ready");
                        Meter(identity, entry.Fragments, Math.Max(1, offer.Cost));
                    }
                    Text(line, "›", "section").AddToClassList("collection-roster-arrow");
                }
            }
            if (!anyVisible)
                Text(parent, "No units in this view.", "detail").AddToClassList("collection-empty-state");
        }

        private static void BuildUnitStats(VisualElement parent, PreparationUnit unit)
        {
            var stats = Row(parent); stats.AddToClassList("stat-row");
            Stat(stats, "HEALTH", unit.Health.ToString()); Stat(stats, "ARMOR", unit.Armor.ToString());
            Stat(stats, "INITIATIVE", unit.Initiative.ToString()); Stat(stats, "MOVEMENT", unit.Movement.ToString("0.##"));
            var attack = unit.Abilities.Single(a => a.Slot == AbilitySlot.NormalAttack).Effect;
            Stat(stats, "ATTACK POWER", attack.Amount.ToString()); Stat(stats, "ATTACK RANGE", attack.Range.ToString("0.##"));
            Text(parent, "Power is before target defenses. Initiative changes turn order, not the number of turns.", "hint");
        }

        private static void BuildAbilityKit(VisualElement parent, PreparationUnit unit)
        {
            Text(parent, "FOUR ABILITY SLOTS", "eyebrow");
            foreach (var ability in unit.Abilities.OrderBy(a => a.Slot))
            {
                var card = Card(parent, "ability-card");
                Text(card, AbilityName(ability.Slot), "section");
                if (ability.Slot == AbilitySlot.Passive)
                {
                    Text(card, ability.IsPassivePlaceholder ? "Not implemented in this test kit." : "Automatic · " + ability.Passive.Trigger + " · applies " + ability.Passive.StatusId, "detail");
                    Text(card, "No action required", "hint");
                    continue;
                }
                var effect = ability.Effect;
                Text(card, (effect.HasHealthEffect ? effect.Kind + " power " + effect.Amount + " · " : "") + "Range " + effect.Range, "detail");
                Text(card, "Target: " + (effect.Target == AbilityTarget.AllyOrSelf ? "ally or self" : effect.Target.ToString().ToLowerInvariant()) + (effect.StatusId == null ? "" : " · applies " + effect.StatusId), "hint");
                string timing = "Available each turn";
                if (ability.Slot == AbilitySlot.Main)
                    timing = "Reusable · ready again " + unit.Availability.MainCooldownTurns + " of this unit's turns after use";
                else if (ability.Slot == AbilitySlot.Signature)
                {
                    switch (unit.Availability.SignatureRequirement)
                    {
                        case SignatureReadiness.ReadyAtDeployment: timing = "Ready at deployment"; break;
                        case SignatureReadiness.AfterNormalAttack: timing = "Ready after this unit uses its normal attack"; break;
                        case SignatureReadiness.AfterMainAbility: timing = "Ready after this unit uses its main ability"; break;
                        default: timing = "Requires its authored battle condition"; break;
                    }
                    timing = "Once per battle · " + timing;
                }
                Text(card, timing + " · Costs one action", "ability-timing");
            }
        }

        private void BuildResults(VisualElement parent)
        {
            var r = menuView.Results;
            string attempt = r.Result.AttemptId;
            bool victory = r.Result.Outcome == MissionOutcome.Victory;
            var summary = Card(parent, "result-summary");
            summary.EnableInClassList("defeat-summary", !victory);
            Text(summary, "EXPEDITION RESULT", "eyebrow");
            Text(summary, victory ? "Victory" : "Defeat", "display-title");
            Text(summary, MissionName(r.Result.MissionId) + " · Round " + r.Result.Round, "section");
            Text(summary, victory ? "Objective achieved." : "Regroup and try a new approach.", "detail");
            if(victory && WorldFiveRouteRecovery.TryGet(r.Result.MissionId,out var chapter))
                Text(summary,chapter.Success,"detail");
            if(victory&&WorldFiveModeExpansion.TryGetAny(r.Result.MissionId,out var modeStage))
                Text(summary,modeStage.Success,"detail");
            if(r.Result.MissionId==WorldFiveModeExpansion.HordeRunId)
                Text(summary,"Horde · "+WorldFiveModeExpansion.HordeWave(r.Result)+
                    " / 6 waves cleared · "+WorldFiveModeExpansion.HordeScore(r.Result)+
                    " run points · "+r.Result.Round+" rounds","section");
            if (actOneStudy && r.Result.MissionId == WorldFiveStorySequence.FirstCampaignMissionId && victory)
                Text(summary, "The attackers are Ashbound. Their empty harnesses and damaged route " +
                    "equipment point toward deliberate sabotage. The Continuance must investigate.", "detail");
            Text(summary, r.Claimed ? "Progress saved" : "Save the result to continue", "result-assurance");
            Text(summary, r.Claimed ? "SAVED" : "REWARDS PENDING", "result-status");

            var rewards = Card(parent, "result-rewards");
            Text(rewards, !victory ? "Battle rewards" : r.IsFirstClear ? "First-clear rewards" : "Replay rewards", "section");
            if (r.Grants.Count == 0) Text(rewards, "No resources awarded this attempt.", "detail");
            foreach (var grant in r.Grants)
            {
                var row = Row(rewards); row.AddToClassList("result-reward-row");
                var identity = new VisualElement(); identity.AddToClassList("reward-identity"); row.Add(identity);
                Text(identity, DisplayResourceName(grant.ResourceId), "detail");
                Text(identity, (r.Claimed ? "Total held: " : "Currently held: ") + menuView.Progress.Balance(grant.ResourceId), "hint");
                Text(row, "+" + grant.Amount, "reward-amount");
            }
            Text(rewards, r.Claimed ? r.Grants.Count == 0 ? "Your battle result is saved." : "These rewards are saved to your profile." : "Save this result before continuing.", "hint");
            Primary(rewards, r.Claimed ? "Result saved" : r.Grants.Count == 0 ? "Save result" : "Collect rewards", () => {
                menu.ClaimRewards(attempt); menuScroll = null; message = "Result saved. Choose your next step.";
            }, r.CanClaim);

            if (!r.Claimed)
            {
                Text(parent, "After saving, continue your campaign, replay, or review your units.", "hint");
                return;
            }

            var detailsToggle=Button(parent,
                showResultDetails?"HIDE UNIT PROGRESS  −":"VIEW UNIT PROGRESS  +",
                ()=>showResultDetails=!showResultDetails);
            detailsToggle.AddToClassList("results-disclosure-223");
            if(showResultDetails)
            {
            var collection = menu.Collection.Read();
            foreach (var unit in collection.Factions.SelectMany(f => f.Units).Where(u => r.Grants.Any(g => g.ResourceId == u.FragmentResourceId)))
            {
                var progress = Card(parent, "reward-unit-progress");
                string id = unit.Unit.Definition.Id;
                var offer = unit.Unit.Owned ? unit.Advance : unit.Unlock;
                bool nextRank = offer.RankAfter > offer.RankBefore;
                bool available = !unit.Unit.Owned || nextRank;
                bool enough = available && unit.Fragments >= offer.Cost;
                Text(progress, DisplayUnitName(id) + " · " + (unit.Unit.Owned ? "Rank " + unit.Unit.Rank : "Locked"), "section");
                Text(progress, available ? unit.Fragments + " / " + offer.Cost + " fragments" : unit.Fragments + " fragments held", "detail");
                if (available) Meter(progress, unit.Fragments, Math.Max(1, offer.Cost));
                Text(progress, enough ? unit.Unit.Owned ? "Fragments ready for advancement" : "Fragments ready to unlock" : available ? offer.MissingFragments + " more fragments needed" : "No further advancement available in this test kit.", "hint");
                Button(progress, enough ? "Review unit  ›" : "Inspect unit  ›", () => LeaveResults(attempt, Page.Collection, unitId: id));
            }
            }

            var next = Card(parent, "result-next");
            Text(next, "WHAT’S NEXT", "eyebrow");
            var mission = menuView.Missions.Single(m => m.Definition.Id == r.Result.MissionId);
            var campaign = menuView.Campaigns.FirstOrDefault(c => c.CampaignId == mission.CampaignId);
            var nextMission = campaign?.AvailableMissions.Select(id => menuView.Missions.Single(m => m.Definition.Id == id))
                .FirstOrDefault(m => m.Available && !m.IsReplay);
            if (campaign != null && campaign.IsComplete && !campaign.RewardsClaimed)
            {
                Text(next, "Campaign complete", "section");
                Text(next, "Your separate, one-time campaign rewards are ready to review.", "detail");
                Primary(next, "Review campaign rewards  ›", () => LeaveResults(attempt,
                    wildlifeStudy&&campaign.CampaignId==WorldFivePlayableSlice.CampaignId?Page.Completion:Page.Home));
            }
            else if(victory&&WorldFiveModeExpansion.IsModeMission(r.Result.MissionId))
                Primary(next,"Continue this mode  ›",()=>LeaveResults(attempt,Page.OtherModes));
            else if (victory && nextMission != null)
                Primary(next, "Next mission · " + MissionName(nextMission.Definition.Id), () => LeaveResults(attempt, Page.Briefing, nextMission.Definition.Id));
            // The next actionable goal is primary. Optional replay and
            // collection shortcuts are secondary; avoid five equal-sized CTAs.
            if (mission.Available && !victory)
                Button(next, "RETRY MISSION  ›", () => LeaveResults(attempt, Page.Briefing, r.Result.MissionId))
                    .AddToClassList("results-retry-223");
            var shortcuts=Row(next);
            shortcuts.AddToClassList("results-shortcuts-223");
            Button(shortcuts, "UNITS", () => LeaveResults(attempt, Page.Collection))
                .AddToClassList("results-shortcut-223");
            Button(shortcuts, "CAMPAIGNS", () => LeaveResults(attempt, Page.Battles))
                .AddToClassList("results-shortcut-223");
            Button(shortcuts, "HOME", () => LeaveResults(attempt, Page.Home))
                .AddToClassList("results-shortcut-223");
            if(victory && mission.Available && showResultDetails)
                Button(next, "Replay mission  ›", () => LeaveResults(attempt, Page.Briefing, r.Result.MissionId));
        }

        private void LeaveResults(string attempt, Page destinationPage, string missionId = null, string unitId = null)
        {
            menu.ReturnToSelection(attempt);
            showResultDetails=false;
            inBattle = false; inspectedUnit = unitId;
            rosterReturnOffset = null;
            Navigate(destinationPage);
            if (missionId != null) SelectMission(missionId);
        }

        private void BuildBattle()
        {
            var b = battleView.Battle;
            bool extraction = b.RescueCarrierId != null &&
                b.Objectives.Any(o => o.Kind == ObjectiveKind.RescueAndExtract &&
                    o.Rescued && o.Status == ObjectiveStatus.Active);
            root.EnableInClassList("rescue-extraction-mode",extraction);
            root.EnableInClassList("rescue-objective-mode",b.RescueCarrierId != null);
            if (b.Phase != BattleSessionPhase.PlayerInput) lastTapUnitId = null;
            var top = Card(content, "battle-header");
            if(b.MissionId==WorldFiveModeExpansion.HordeRunId)
            {
                int completed=b.Objectives.Count(o=>o.Kind==ObjectiveKind.Defeat &&
                    o.Status==ObjectiveStatus.Completed);
                bool preparing=b.Objectives.Any(o=>o.Kind==ObjectiveKind.Stabilize &&
                    o.Status==ObjectiveStatus.Active &&
                    b.Objectives.TakeWhile(x=>x.Id!=o.Id)
                        .Where(x=>x.Kind==ObjectiveKind.Defeat).All(x=>x.Status==ObjectiveStatus.Completed));
                Text(top,"HORDE · "+(preparing?"PREPARE FOR WAVE "+(completed+1):
                    "WAVE "+Math.Min(6,completed+1)+" / 6"),"battle-kicker");
                Text(top,preparing?"Heal, reposition, then tap the rally marker when ready.":
                    "Hold the same squad · Health and signatures carry across every wave.","hint");
            }
            var line = Row(top); line.AddToClassList("battle-title-row");
            var actor = b.Units.FirstOrDefault(u => u.Id == b.Activation?.UnitId);
            var exit = Button(line, "‹", () => { input.Cancel(); inBattle = false; battleDetails = false; Navigate(Page.Home); }, !battleView.IsAnimating);
            exit.AddToClassList("mobile-battle-back"); exit.tooltip = "Return Home · battle saved";
            // The primary objective always reflects the real objective kind;
            // bonus goals remain a small secondary progress counter.
            BattleObjectiveGuidance.Header(line, b.Objectives);
            long turnId = b.Activation?.ActivationId ?? 0;
            var end = Button(line, "END TURN  \u2192", () => Handle(input.EndTurn(turnId)),
                !battleView.IsAnimating && b.Phase == BattleSessionPhase.PlayerInput &&
                battleView.Pending == null);
            end.AddToClassList("mobile-battle-end"); end.tooltip = "End this unit's turn";
            var stage = new VisualElement(); stage.AddToClassList("battle-stage"); content.Add(stage);
            surface = new VisualElement { name = "battle-surface" }; surface.style.flexGrow = 1; surface.style.minHeight = 100;
            surface.style.overflow = Overflow.Hidden; stage.Add(surface);
            surface.RegisterCallback<PointerDownEvent>(e => {
                // The inset is informational, never a second command surface.
                if (battleRadar != null && battleRadar.worldBound.Contains(e.position)) { pointer = -1; return; }
                if (e.button != 0 || !e.isPrimary || pointer != -1) { pointer = -1; return; }
                pointer = e.pointerId; pointerStart = e.position;
            });
            surface.RegisterCallback<PointerCancelEvent>(_ => pointer = -1);
            surface.RegisterCallback<PointerLeaveEvent>(_ => pointer = -1);
            surface.RegisterCallback<PointerUpEvent>(e => {
                bool inset = battleRadar != null && battleRadar.worldBound.Contains(e.position);
                bool tap = !inset && pointer == e.pointerId && e.button == 0 &&
                    e.isPrimary && Vector2.Distance(pointerStart, (Vector2)e.position) <= 12;
                pointer = -1; e.StopPropagation();
                if (tap && !dirty && playback == null && !suspended && !battleDetails) Guard(() => Pick((Vector2)e.position));
            });
            var mission = catalog.Missions[b.MissionId];
            field.ConfigureWildlifeActors(mission.Actors,b.MissionId);
            field.Show(battleView, input.ReadPlanning(), mission.Objectives, surface, mission.EnvironmentKey,mission.ProceduralCover);
            // A read-only overhead schematic reinforces world-specific map
            // wayfinding without inventing collision routes or adding UI prose.
            battleRadar = BattleObjectiveGuidance.Radar(surface, mission, b);
            if (b.Activation != null)
            {
                if (announcedAttempt != b.AttemptId || announcedActivation != b.Activation.ActivationId)
                { announcedAttempt = b.AttemptId; announcedActivation = b.Activation.ActivationId; turnCueUntil = Time.unscaledTime + 1.6f; }
                turnCue = Text(surface, (actor?.IsEnemyControlled == true ? "ENEMY TURN" : "YOUR TURN") + " · " + BattleActorName(b.Activation.UnitId), "turn-cue");
                turnCue.pickingMode = PickingMode.Ignore;
                turnCue.style.display = Time.unscaledTime < turnCueUntil ? DisplayStyle.Flex : DisplayStyle.None;
            }
            // Fixed footer height prevents previews changing the camera viewport under a second tap.
            var footer = new ScrollView(ScrollViewMode.Vertical); footer.AddToClassList("battle-dock");
            footer.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            footer.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            stage.Add(footer);
            controls = new VisualElement(); controls.AddToClassList("controls"); footer.Add(controls);
            BuildControls();
            if (battleDetails)
            {
                var details = new ScrollView(ScrollViewMode.Vertical); details.AddToClassList("battle-details");
                details.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
                details.verticalScrollerVisibility = ScrollerVisibility.Hidden;
                details.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
                details.RegisterCallback<PointerUpEvent>(e => e.StopPropagation());
                surface.Add(details);
                Text(details, MissionName(b.MissionId) + " · Round " + b.Round, "section");
                Text(details, "Next: " + string.Join(" → ", b.UpcomingTurns.Take(4).Select(BattleActorName)), "detail");
                var inspected = b.Units.FirstOrDefault(u => u.Id == battleView.SelectedUnitId) ?? actor;
                if (inspected?.Health != null) Text(details, BattleActorName(inspected.Id) + " · HP " + inspected.Health.CurrentHealth + "/" + inspected.Health.MaximumHealth + " · Armor " + inspected.EffectiveArmor, "detail");
                if (inspected?.IsEnemyControlled == true)
                {
                    var threat=BattleEnemyThreat(inspected.Id);
                    if(threat!=null)
                    {
                        Text(details,"ENEMY PROFILE · "+threat.Role,"section");
                        Text(details,threat.Readout,"detail");
                    }
                }
                Text(details, "PASSIVE · " + (actor == null ? "No active unit" :
                    catalog.Units.TryGetValue(actor.Id,out var unitDefinition) &&
                    catalog.Kits.TryGetValue(unitDefinition.KitId,out var kitDefinition) &&
                    catalog.Abilities.TryGetValue(kitDefinition.AbilityIds[(int)AbilitySlot.Passive],out var passiveAbility)
                        ? passiveAbility.IsPassivePlaceholder
                            ? "This prototype unit has no authored passive effect yet."
                            : "An always-on passive is configured for this unit."
                        : "Passive data unavailable for this actor."), "detail");
                foreach (var action in b.Actions.Where(a => a.Slot != AbilitySlot.Passive))
                {
                    var ability = actor?.Abilities.FirstOrDefault(a => a.Slot == action.Slot);
                    Text(details, AbilityName(action.Slot) + " · " + AbilityReadiness(action, actor) + (ability == null ? "" : " · Range " + ability.Range), "detail");
                }
                foreach (var objective in input.ReadPlanning().Objectives.Where(o =>
                    catalog.Missions[b.MissionId].Objectives.Any(d =>
                        d.Id == o.Id && d.Interaction != null)))
                    Text(details, "Interact · " + ObjectiveReadiness(objective.Failure), "detail");
                if (b.RescueCarrierId != null)
                    Text(details,"RESCUE: The traveler is carried by " +
                        DisplayUnitName(b.RescueCarrierId) + ". You do NOT control the rescued NPC. " +
                        "After picking them up, move the carrier into the marked gold EXIT zone.", "detail");
                Text(details, "Tap a unit once to inspect health, armor and attacks. Double-tap an enemy for a normal attack. Choose Ability or Ult to target special actions. Tap ground to move and objectives to interact.", "detail");
                Button(details, "Back to battle", () => battleDetails = false);
            }
        }

        private void BuildControls()
        {
            controls.Clear();
            var b = battleView.Battle;
            bool ready = !battleView.IsAnimating && !suspended && !battleDetails &&
                b.Phase == BattleSessionPhase.PlayerInput;
            var active = b.Units.FirstOrDefault(u => u.Id == b.Activation?.UnitId);
            // Always state the actual next player action within the battle dock.
            // Secure objectives require occupying a zone, not tapping a device.
            BattleObjectiveGuidance.NextStep(controls,catalog.Missions[b.MissionId],b);
            // No world-space HP bars: the active unit's vital state is always
            // visible above abilities. Tapping any other unit adds its own
            // inspect-only line, without granting control or spending actions.
            var status = new VisualElement(); status.AddToClassList("mobile-combat-status"); controls.Add(status);
            var current = Row(status); current.AddToClassList("mobile-active-unit");
            // Show production model portraits when the parallel asset team has
            // registered one; never instantiate a model or steal its texture.
            var portrait = new VisualElement { pickingMode = PickingMode.Ignore };
            portrait.AddToClassList("battle-active-portrait");
            current.Add(portrait);
            // Keep the portrait's texture variable distinct from the pending
            // command preview declared later in this same battle UI method.
            Texture unitPortraitTexture = active?.Id == null ? null :
                FrontiersPreviewRegistry.Source?.GetUnitPreview(active.Id);
            if (unitPortraitTexture != null)
            {
                var modelImage = new Image { image=unitPortraitTexture, scaleMode=ScaleMode.ScaleToFit,
                    pickingMode=PickingMode.Ignore };
                modelImage.AddToClassList("battle-active-portrait-image");
                portrait.Add(modelImage);
            }
            else
                Text(portrait,active?.IsEnemyControlled == true ? "ENEMY" : "UNIT",
                    "battle-active-portrait-fallback").pickingMode = PickingMode.Ignore;
            Text(current, "ACTIVE  " + BattleActorName(active?.Id), "mobile-actor-name");
            Text(current, (b.Activation?.MovementRemaining.ToString("0.#") ?? "0") + " MOVE",
                "mobile-actor-move");
            Text(current, b.Activation?.PrimaryActionAvailable == true ? "ACTION READY" : "ACTION SPENT",
                "mobile-actor-action");
            if (active?.Health != null)
            {
                var vitals = Row(status); vitals.AddToClassList("mobile-health-row");
                Text(vitals, "HP  " + active.Health.CurrentHealth + " / " +
                    active.Health.MaximumHealth, "mobile-hp-value");
                Meter(vitals, active.Health.CurrentHealth, active.Health.MaximumHealth);
                Text(vitals, "ARMOR  " + (active.EffectiveArmor?.ToString() ?? "—"),
                    "mobile-armor-value");
            }
            var inspected = b.Units.FirstOrDefault(u =>
                u.Id == battleView.SelectedUnitId && u.IsEligible);
            if (inspected != null)
            {
                var selected = Row(status); selected.AddToClassList("mobile-inspected-unit");
                Text(selected, (inspected.IsEnemyControlled ? "ENEMY  " : "ALLY  ") +
                    BattleActorName(inspected.Id), "mobile-inspected-name");
                var threat=BattleEnemyThreat(inspected.Id);
                if(threat!=null)
                    Text(selected, "THREAT · " + threat.Role, "ashbound-threat-role");
                // Long threat narration belongs in the expanded inspection
                // overlay. The always-visible dock stays compact on phones.
                if (inspected.Health != null)
                    Text(selected, "HP " + inspected.Health.CurrentHealth + "/" +
                        inspected.Health.MaximumHealth + "  •  ARM " +
                        (inspected.EffectiveArmor?.ToString() ?? "—"), "mobile-inspected-vitals");
                var attack = inspected.Abilities.FirstOrDefault(a =>
                    a.Slot == AbilitySlot.NormalAttack);
                if (attack != null)
                    Text(selected, "ATK " + (attack.HasHealthEffect ? attack.Amount.ToString() : "STATUS") +
                        " · RNG " + attack.Range.ToString("0.#"), "mobile-inspected-attack");
            }

            // Ground taps move and objective taps interact. Do not keep
            // redundant Move/Stabilize/End Turn button rows on the screen.
            var row = Row(controls); row.AddToClassList("mobile-ability-strip");
            if (battleView.Pending != null)
            {
                var pending = battleView.Pending;
                var preview = pending.Kind == IntentKind.Movement
                    ? "MOVE " + pending.Movement.Cost.ToString("0.#")
                    : pending.Kind == IntentKind.Interaction ? "INTERACT"
                    : TargetSummary(pending.Target);
                Text(row, preview, "mobile-action-preview");
                var confirm = Primary(row, "CONFIRM", () => Handle(input.Confirm(pending.Id)), ready);
                confirm.AddToClassList("mobile-confirm");
                var cancel = Button(row, "CANCEL", () => Handle(input.Cancel()), ready);
                cancel.AddToClassList("mobile-cancel");
            }
            else
            {
                // Normal attacks are touch-only: tap to inspect, then
                // double-tap an enemy to preview and commit safely.
                // Record unavailable reasons once per dock, instead of
                // stacking an independent message under each ability.
                var unavailable = new List<string>();
                foreach (var a in b.Actions.Where(a => a.Slot == AbilitySlot.Main ||
                    a.Slot == AbilitySlot.Signature))
                {
                    var slot = a.Slot;
                    var title = slot == AbilitySlot.Main ? "ABILITY" : "ULT";
                    var button = Button(row, title, () => {
                        lastTapUnitId = null;
                        Handle(input.SelectAbility(slot));
                    }, ready && a.CanSelect);
                    button.AddToClassList("mobile-ability-button");
                    string readiness=AbilityReadiness(a,active);
                    button.tooltip = AbilityName(slot) + " · " + readiness;
                    // A disabled ability must explain itself *on a phone*;
                    // hover-only tooltips cannot be the sole source of status.
                    if (ready && !a.CanSelect)
                        unavailable.Add(title + " · " + readiness);
                    button.EnableInClassList("selected", battleView.SelectedAbility == slot);
                }
                var passive = Button(row, "ⓘ", () => battleDetails = !battleDetails);
                passive.AddToClassList("mobile-passive-button");
                passive.tooltip = AbilityName(AbilitySlot.Passive) + " · Passive and unit details";
                if (ready && unavailable.Count > 0)
                    Text(controls, string.Join("    /    ", unavailable),
                        "mobile-ability-availability-224");
            }
            // Reuse the authoritative active rescue objective instead of a
            // missing local rescue variable. A rescued passenger is carried
            // by a squad unit; the passenger never becomes a separate actor.
            bool carryingForExtraction = b.RescueCarrierId != null &&
                b.Objectives.Any(o => o.Kind == ObjectiveKind.RescueAndExtract &&
                    o.Rescued && o.Status == ObjectiveStatus.Active);
            if (carryingForExtraction && b.Activation?.UnitId == b.RescueCarrierId &&
                ready && battleView.Pending == null && b.Activation.MovementRemaining > 0)
            {
                // A direct actionable control supplements the world-space exit
                // marker; path legality and saves still go through BattleInteraction.
                var exit = catalog.Missions[b.MissionId].Objectives
                    .FirstOrDefault(o=>o.Kind == ObjectiveKind.RescueAndExtract)?.Zone;
                if (exit != null)
                {
                    var button = Button(controls,"GUIDE CARRIER TO EXIT  \u2192",()=>{
                        var center = new FieldPoint((exit.Min.X+exit.Max.X)/2,0,
                            (exit.Min.Z+exit.Max.Z)/2);
                        var preview = input.TapDestination(center);
                        if (preview.Outcome == InputOutcome.Previewed)
                            preview = input.Confirm(input.Read().Pending.Id);
                        Handle(preview);
                    });
                    button.AddToClassList("battle-rescue-exit-action");
                }
            }
            if (battleRejection != null)
                Text(controls, battleRejection, "mobile-battle-feedback");
            else if (battleView.Pending != null)
                Text(controls, "Review target, then CONFIRM or CANCEL", "mobile-battle-feedback");
        }

        private void Pick(Vector2 panelPosition)
        {
            // Missions 003 and 009 both place a friendly recovery proxy
            // directly over a pickup marker. Tapping the objective must
            // take priority over inspecting that unit on either mission.
            if (worldFiveSlice && battleView != null &&
                (battleView.Battle.MissionId == WorldFiveOpeningTenPrototype.MissionIds[2] ||
                 battleView.Battle.MissionId == WorldFiveOpeningTenPrototype.MissionIds[8]))
            {
                var rescueObjective = catalog.Missions[battleView.Battle.MissionId].Objectives
                    .FirstOrDefault(o => o.Interaction != null && input.ReadPlanning().Objectives
                        .Any(p => p.Id == o.Id && p.CanInteract) &&
                        Vector2.Distance(field.Project(PlaytestBattlefield.Vector(o.Interaction.Point),root),
                            panelPosition) < 32f);
                if (rescueObjective != null)
                {
                    var ready = input.TapObjective(rescueObjective.Id);
                    if (ready.Outcome == InputOutcome.Previewed)
                        ready = input.Confirm(input.Read().Pending.Id);
                    Handle(ready);
                    return;
                }
            }
            string id = field.PickUnit(panelPosition,root);
            if (id != null)
            {
                var unit = battleView.Battle.Units.FirstOrDefault(u => u.Id == id);
                // Special-ability target taps preserve their established
                // preview/confirm behavior. Default selection never attacks.
                if (battleView.SelectedAbility.HasValue)
                {
                    lastTapUnitId = null;
                    Handle(input.TapUnit(id));
                    return;
                }
                bool doubleTap = id == lastTapUnitId &&
                    Time.unscaledTime - lastTapUnitTime <= AttackDoubleTapWindow;
                lastTapUnitId = id;
                lastTapUnitTime = Time.unscaledTime;
                bool canAttack = unit?.IsEnemyControlled == true &&
                    battleView.Battle.Phase == BattleSessionPhase.PlayerInput &&
                    battleView.Pending == null &&
                    battleView.Battle.Actions.Any(a =>
                        a.Slot == AbilitySlot.NormalAttack && a.CanSelect);
                if (doubleTap && canAttack)
                {
                    // Validated double-tap normal attack: select trusted slot,
                    // preview the selected enemy, then commit that *same*
                    // preview through the authoritative transaction.
                    lastTapUnitId = null;
                    var selected = input.SelectAbility(AbilitySlot.NormalAttack);
                    if (selected.Outcome == InputOutcome.Selected)
                    {
                        var preview = input.TapUnit(id);
                        Handle(preview.Outcome == InputOutcome.Previewed
                            ? input.TapUnit(id) : preview);
                        return;
                    }
                    Handle(selected);
                    return;
                }
                // First tap of any friendly/enemy unit is inspection only.
                Handle(input.InspectUnit(id));
                return;
            }
            lastTapUnitId = null;
            // A ready objective can be interacted with by tapping its on-field
            // marker. No additional permanent Stabilize button is required.
            var mission = catalog.Missions[battleView.Battle.MissionId];
            var objective = input.ReadPlanning().Objectives.FirstOrDefault(o => o.CanInteract &&
                mission.Objectives.Any(x => x.Id == o.Id && x.Interaction != null &&
                    Vector2.Distance(field.Project(PlaytestBattlefield.Vector(x.Interaction.Point),root),
                        panelPosition) < 28));
            if (objective != null)
            {
                var result = input.TapObjective(objective.Id);
                if (result.Outcome == InputOutcome.Previewed)
                    result = input.Confirm(input.Read().Pending.Id);
                Handle(result);
                return;
            }
            if (!field.PickGround(panelPosition,root,out var destination)) return;
            // Intentional touch-to-move: use the SAME preview legality and
            // versioned commit/save path as the old Confirm button, including
            // automatically clipped partial movement.
            var move = input.TapDestination(destination);
            if (move.Outcome == InputOutcome.Previewed)
                move = input.Confirm(input.Read().Pending.Id);
            Handle(move);
        }

        private void Handle(BattleInputResult result)
        {
            if (result.Outcome == InputOutcome.Committed) lastTapUnitId = null;
            battleRejection = result.Outcome == InputOutcome.Rejected ? RejectionReason(result) : null;
            message = result.Outcome == InputOutcome.Rejected ? RejectionReason(result)
                : result.Outcome == InputOutcome.Previewed ? "Tap target again to confirm."
                : result.Outcome == InputOutcome.Selected ? "Tap a target."
                : result.Outcome == InputOutcome.Committed ? "Saved." : "Ready.";
            notice.text = message;
            if (result.AnimationId != null)
            {
                battleView = input.Read(); BuildControls();
                playback = StartCoroutine(Animate(result));
            }
            else dirty = true;
        }

        private IEnumerator Animate(BattleInputResult result)
        {
            // Always yield once so the coroutine field is set before completion, including reduced motion.
            yield return null;
            var frames = field.Play(result.Update, reducedMotion ? 0 : .85f);
            while (true)
            {
                bool more = false; object frame = null; Exception error = null;
                try { more = frames.MoveNext(); if (more) frame = frames.Current; }
                catch (Exception e) { error = e; }
                if (error != null) { Guard(() => throw error); yield break; }
                if (!more) break;
                yield return frame;
            }
            // Completion can fail on a damaged/expired battle session.
            // Route the exception to the existing fatal diagnostics instead
            // of silently stranding input behind a live coroutine flag.
            Guard(() => input.CompleteAnimation(result.AnimationId));
            playback = null; dirty = true;
        }

        private void OpenProfile()
        {
            if (worldFiveSlice)
            {
                // V4 never reads/writes the original playtest OR prior
                // World Five V1/V2/V3 profiles. A new content revision gets
                // an independent directory to protect all old checkpoints.
                if (actOneStudy)
                {
                    catalog = wildlifeStudy ? WorldFiveModeExpansion.Create() :
                        varietyStudy ? WorldFiveEncounterVarietyV2.Create() : WorldFiveCombatMechanicsV1.Create();
                    var battles=new DirectoryBattleSaveFiles(savePath);
                    var progress=new DirectoryProgressSaveFiles(savePath);
                    menu=new MissionPresentation(catalog,battles,progress,wildlifeStudy ?
                        WorldFiveTutorialWildlifeV1.ProfileId : varietyStudy ?
                        WorldFiveEncounterVarietyV2.ProfileId : "world-five-act-one-study-01");
                    if (progress.Read(0)!=null || progress.Read(1)!=null) menu.Open();
                    else menu.CreateProfile();
                }
                else
                {
                    catalog = WorldFiveOpeningTenPrototype.Create();
                    menu = WorldFiveOpeningTenPrototype.Open(catalog,
                        new DirectoryBattleSaveFiles(savePath),new DirectoryProgressSaveFiles(savePath));
                }
                legacyProfile = false;
                return;
            }
            var profile = PlaytestProfile.Open(new DirectoryBattleSaveFiles(savePath),
                new DirectoryBattleSaveFiles(Path.Combine(savePath,"Layouts-v2")),new DirectoryProgressSaveFiles(savePath),
                new DirectoryBattleSaveFiles(Path.Combine(savePath,"Layouts-v3")));
            catalog = profile.Catalog; menu = profile.Menu; legacyProfile = profile.IsLegacy;
            if (legacyProfile) message = "Your saved battle is preserved. Finish it to use the new battlefield layouts.";
        }
        private void OpenCampaignPrototypeFromHome()
        {
            // Never let the shared Button wrapper silently swallow an
            // unavailable prototype switch. Offer the existing explicit
            // retreat confirmation, without forfeiting a battle on tap.
            if (menu.Read().Phase == MissionFlowPhase.Battle)
            {
                battleExitPrompt = true;
                message = "Your current battle is saved. Finish it or explicitly end it before switching campaigns.";
                return;
            }
            if (menu.Read().Phase != MissionFlowPhase.Selection)
            {
                message = "Claim your battle result before changing campaigns.";
                return;
            }
            SwitchCampaignPrototype();
        }

        private void OpenWildlifeFromHome() => OpenWildlifeAt(Page.Missions);

        private void OpenWildlifeAt(Page destination)
        {
            if (menu.Read().Phase != MissionFlowPhase.Selection)
            {
                message="Finish your saved battle or claim its result before switching.";
                return;
            }
            var oldMenu=menu; var oldCatalog=catalog; var oldPath=savePath;
            bool oldAct=actOneStudy, oldWorld=worldFiveSlice, oldLegacy=legacyProfile,
                oldVariety=varietyStudy, oldWildlife=wildlifeStudy;
            try
            {
                wildlifeStudy=true; varietyStudy=true; actOneStudy=true; worldFiveSlice=true;
                savePath=Path.Combine(Application.persistentDataPath,"WorldFiveNativeEcology-v2");
                input=null; battleView=null; inBattle=false;
                OpenProfile();
                selectedCampaign=WorldFiveOpeningTenPrototype.CampaignId;
                missionWindow=-1;
                page=destination;
                message=destination==Page.Home
                    ? "Your progress saves automatically."
                    : "World Five · Your existing progress is retained.";
                dirty=true;
            }
            catch(Exception error)
            {
                menu=oldMenu; catalog=oldCatalog; savePath=oldPath;
                actOneStudy=oldAct; worldFiveSlice=oldWorld; legacyProfile=oldLegacy;
                varietyStudy=oldVariety; wildlifeStudy=oldWildlife;
                Debug.LogException(error,this);
                message="Native wildlife study could not open; prior progress remains unchanged.";
            }
        }

        private void OpenEncounterVarietyFromHome()
        {
            if (menu.Read().Phase != MissionFlowPhase.Selection)
            {
                message="Finish your saved battle or claim its result before switching.";
                return;
            }
            var oldMenu=menu; var oldCatalog=catalog; var oldPath=savePath;
            bool oldAct=actOneStudy, oldWorld=worldFiveSlice, oldLegacy=legacyProfile,
                oldVariety=varietyStudy;
            try
            {
                wildlifeStudy=false; varietyStudy=true; actOneStudy=true; worldFiveSlice=true;
                savePath=Path.Combine(Application.persistentDataPath,"WorldFiveEncounterVariety-v3");
                input=null; battleView=null; inBattle=false;
                OpenProfile();
                selectedCampaign=WorldFiveOpeningTenPrototype.CampaignId;
                missionWindow=-1;
                page=Page.Missions;
                message="World Five encounter study · Missions 11–14 after tutorial · separate progress.";
                dirty=true;
            }
            catch(Exception error)
            {
                menu=oldMenu; catalog=oldCatalog; savePath=oldPath;
                actOneStudy=oldAct; worldFiveSlice=oldWorld; legacyProfile=oldLegacy;
                varietyStudy=oldVariety;
                Debug.LogException(error,this);
                message="Encounter variety study could not open. Prior saves remain unchanged.";
            }
        }

        private void OpenActOneFromHome()
        {
            if (menu.Read().Phase != MissionFlowPhase.Selection)
            {
                message="Finish your saved battle or claim its result before switching.";
                return;
            }
            var oldMenu=menu; var oldCatalog=catalog; var oldPath=savePath;
            bool oldAct=actOneStudy, oldWorld=worldFiveSlice, oldLegacy=legacyProfile;
            try
            {
                actOneStudy=true; worldFiveSlice=true; varietyStudy=false; wildlifeStudy=false;
                savePath=Path.Combine(Application.persistentDataPath,"WorldFiveActOneStudy-v1");
                input=null; battleView=null; inBattle=false;
                OpenProfile();
                selectedCampaign=WorldFiveOpeningTenPrototype.CampaignId;
                missionWindow=-1;
                page=Page.Missions;
                message="World Five Act One study · Mission 11 follows the tutorial · independent progress.";
                dirty=true;
            }
            catch(Exception error)
            {
                menu=oldMenu; catalog=oldCatalog; savePath=oldPath;
                actOneStudy=oldAct; worldFiveSlice=oldWorld; legacyProfile=oldLegacy;
                Debug.LogException(error,this);
                message="Act One study could not open. Your earlier profile is unchanged.";
            }
        }

        private void SwitchCampaignPrototype()
        {
            if (menu.Read().Phase != MissionFlowPhase.Selection)
                throw new InvalidOperationException("Finish your active battle before changing playtest campaigns.");
            bool openWorldFive = !worldFiveSlice;
            // A failure opening the optional prototype must not strand the
            // entire app in an unusable fatal screen. Preserve the previously
            // loaded profile, catalog and path, then display a visible error.
            bool previousMode = worldFiveSlice;
            bool previousActOne = actOneStudy;
            bool previousVariety = varietyStudy;
            bool previousWildlife = wildlifeStudy;
            string previousPath = savePath;
            var previousMenu = menu;
            var previousCatalog = catalog;
            bool previousLegacy = legacyProfile;
            try
            {
                worldFiveSlice = openWorldFive;
                actOneStudy = false;
                varietyStudy = false;
                wildlifeStudy = false;
                savePath = Path.Combine(Application.persistentDataPath,
                    worldFiveSlice ? "WorldFiveOpeningTen-v4" : "AbstractPlaytest-v1");
                input = null; battleView = null; inBattle = false;
                battleExitPrompt = false; inspectedUnit = null;
                squadInspection = null; collectionDetailsExpanded = false;
                OpenProfile();
                if (openWorldFive && !menu.Read().Campaigns.Any(
                    c => c.CampaignId == WorldFiveOpeningTenPrototype.CampaignId &&
                        c.TotalMissions == WorldFiveOpeningTenPrototype.MissionIds.Count))
                    throw new InvalidOperationException("The World Five mission path is missing from the prototype catalog.");
                // Do not leave the player on Home after a successful switch.
                // Show ten authored missions at once; mission 001 is available
                // and the rest retain the original sequential unlock rules.
                selectedCampaign = openWorldFive ? WorldFiveOpeningTenPrototype.CampaignId : null;
                page = openWorldFive ? Page.Missions : Page.Home;
                message = openWorldFive
                    ? "World Five missions 001–010 · V4 saves separately. Select a mission."
                    : "Original playtest · previous progress restored";
            }
            catch (Exception e)
            {
                worldFiveSlice = previousMode;
                actOneStudy = previousActOne;
                varietyStudy = previousVariety;
                wildlifeStudy = previousWildlife;
                savePath = previousPath;
                menu = previousMenu;
                catalog = previousCatalog;
                legacyProfile = previousLegacy;
                page = Page.Home;
                selectedCampaign = null;
                Debug.LogException(e, this);
                message = "World Five could not open. See the Console; your original profile is unchanged.";
            }
        }
        private void Reload()
        {
            if (playback != null) { StopCoroutine(playback); playback = null; }
            // Cancelled playback does not run its iterator's final cleanup.
            // Reset cosmetic impulse/rig state before loading the last
            // committed authoritative snapshot.
            field?.Hide();
            input = null; battleView = null;
            lastTapUnitId = null; battleRejection = null;
            menu.Open();
            message = "Resumed the latest saved state. Unconfirmed previews are discarded.";
        }
        private void UpdateInterruption()
        {
            pointer = -1;
            var decision=PlaytestResumeGate217.Evaluate(suspended,
                appPaused,appFocused,reloadAfterInterruption);
            suspended=decision.Suspended;
            if (suspended)
            {
                reloadAfterInterruption = true;
                lastTapUnitId = null;
                return;
            }
            if (!decision.Restore) return;
            reloadAfterInterruption = false;
            if (menu != null && !fatal)
                Guard(() => { Reload(); dirty = true; });
        }
        private void OnApplicationPause(bool paused)
        {
            appPaused = paused;
            UpdateInterruption();
        }
        private void OnApplicationFocus(bool focused)
        {
            appFocused = focused;
            UpdateInterruption();
        }
        private void Guard(Action action)
        {
            try { action(); }
            catch (Exception e)
            {
                fatal = true; pointer = -1;
                heading.style.display = DisplayStyle.Flex;
                root.RemoveFromClassList("battle-mode");
                root.RemoveFromClassList("home-mode");
                root.RemoveFromClassList("primary-tab-mode");
                root.RemoveFromClassList("ambient-menu-mode");
                root.RemoveFromClassList("campaign-mode");
                root.RemoveFromClassList("results-mode");
                root.RemoveFromClassList("unit-mode");
                root.RemoveFromClassList("briefing-mode");
                homeBackdrop.style.display = DisplayStyle.None;
                if (playback != null) { StopCoroutine(playback); playback = null; }
                Debug.LogException(e, this);
                if (notice != null) notice.text = "Playtest stopped: " + e.Message;
                content.Clear(); surface = null; field?.Hide();
                Text(content, "Your save has not been reset. See the Console for the error. Stop Play mode before copying the save folder for diagnosis.", "detail");
                Text(content, savePath ?? "", "detail");
                var diagnosticsScroll = new ScrollView(ScrollViewMode.Vertical);
                diagnosticsScroll.style.flexGrow = 1; diagnosticsScroll.style.minHeight = 0;
                content.Add(diagnosticsScroll); BuildDiagnostics(diagnosticsScroll);
            }
        }
        private void Navigate(Page destinationPage)
        {
            // Re-selecting the active primary tab must not jump the user's
            // scroll position back to the top. Explicit detail-to-list
            // navigation still clears its own inspected-unit state upstream.
            bool changingPage = page != destinationPage;
            menuReturnOffset = null;
            menu.Collection.Cancel();
            page = destinationPage;
            if (changingPage)
            {
                menuScroll = null;
                if(destinationPage==Page.Missions)missionWindow=-1;
            }
            battleExitPrompt = false;
            message = "Your progress saves automatically.";
        }
        private void OpenGuide()
        {
            guideParent = page;
            Navigate(Page.Guide);
        }

        private void NavigateBack(Page destination)
        {
            bool returningFromBriefing = page == Page.Briefing;
            if (page == Page.Collection && destination == Page.Collection)
            {
                // Back first closes an unconfirmed offer, then the profile.
                if (renderedOffer)
                {
                    menu.Collection.Cancel();
                    return;
                }
                ReturnToRoster();
                return;
            }
            Navigate(destination);
            if (!returningFromBriefing) return;
            if (destination == Page.Missions && missionListReturnCampaign == selectedCampaign)
            {
                missionWindow = missionListReturnWindow;
                menuReturnOffset = missionListReturnOffset;
            }
            else if (destination == Page.OtherModes)
                menuReturnOffset = modesReturnOffset;
        }

        private void ReturnToRoster()
        {
            inspectedUnit = null;
            collectionDetailsExpanded = false;
            Navigate(Page.Collection);
            menuReturnOffset = rosterReturnOffset;
            rosterReturnOffset = null;
        }

        private void BuildMobilePageHeader(VisualElement parent, bool offerOpen)
        {
            if (menuView.Phase == MissionFlowPhase.Results) return;
            bool unitDetail = page == Page.Collection && inspectedUnit != null;
            bool topLevel = Nav.IsPrimary(page) && !unitDetail;
            if (topLevel)
            {
                var hero = new VisualElement { pickingMode = PickingMode.Ignore };
                hero.AddToClassList("shell-tab-hero");
                parent.Add(hero);
                var copy = new VisualElement { pickingMode = PickingMode.Ignore };
                copy.AddToClassList("shell-tab-hero-copy");
                hero.Add(copy);
                Text(copy, "NINEFOLD · FRONTIERS", "shell-tab-eyebrow").pickingMode = PickingMode.Ignore;
                Text(copy, Nav.Title(page), "shell-tab-title").pickingMode = PickingMode.Ignore;
                string description = page == Page.Battles ? "CHOOSE A CAMPAIGN" :
                    page == Page.Collection ? "MANAGE YOUR ROSTER" : "HORDE · PATHWEAVE · WORLD COLLISION";
                Text(copy, description, "shell-tab-subtitle").pickingMode = PickingMode.Ignore;
                return;
            }
            var header = Row(parent);
            header.AddToClassList("native-page-bar");
            var destination = Nav.Back(page, briefingParent, guideParent, unitDetail);
            if (destination.HasValue)
            {
                Page backTo = destination.Value;
                var back = Button(header, "‹", () => NavigateBack(backTo));
                back.AddToClassList("native-top-back");
                back.tooltip = unitDetail && offerOpen ? "Back to unit profile" : "Back to " + Nav.Title(backTo);
            }
            else
            {
                var brand = Text(header, "N", "native-top-emblem");
                brand.pickingMode = PickingMode.Ignore;
            }
            Text(header, Nav.Title(page).ToUpperInvariant(), "native-top-title").pickingMode = PickingMode.Ignore;
            var spacer = new VisualElement { pickingMode = PickingMode.Ignore };
            spacer.AddToClassList("native-top-spacer"); header.Add(spacer);
        }

        private static readonly Page[] MainTabs = { Page.Home, Page.Battles, Page.OtherModes, Page.Collection };

        private void BuildNavigation(VisualElement parent)
        {
            var nav = Row(parent); nav.AddToClassList("navigation");
            nav.AddToClassList("unified-navigation");
            nav.AddToClassList("menu-wayfinding");
            Page currentTab = Nav.ActiveTab(page, briefingParent);
            foreach (var target in MainTabs)
            {
                var destinationPage = target;
                var label = Nav.Title(target);
                var button = Button(nav, "", () => {
                    if (!Nav.TabChangesPage(page, destinationPage, inspectedUnit != null)) return;
                    if (destinationPage == Page.Collection && page == Page.Collection)
                    {
                        ReturnToRoster();
                        return;
                    }
                    if (destinationPage == Page.Collection)
                    {
                        inspectedUnit = null;
                        collectionDetailsExpanded = false;
                        rosterReturnOffset = null;
                    }
                    Navigate(destinationPage);
                });
                button.AddToClassList("nav-button");
                button.AddToClassList("unified-nav-button");
                var indicator = new VisualElement { pickingMode = PickingMode.Ignore };
                indicator.AddToClassList("menu-tab-indicator");
                button.Add(indicator);
                if (target == Page.OtherModes)
                {
                    var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                    icon.AddToClassList("menu-missions-glyph");
                    for (int i=0; i<3; i++)
                    {
                        var line = new VisualElement { pickingMode = PickingMode.Ignore };
                        line.AddToClassList("menu-missions-stroke");
                        icon.Add(line);
                    }
                    button.Add(icon);
                }
                else HomeIcon(button, target == Page.Home ? "home" : target == Page.Collection ? "units" : "routes");
                Text(button, label, "nav-label"); button.tooltip = label;
                button.EnableInClassList("selected", currentTab == target);
            }
        }
        private void BuildOtherModes(VisualElement parent)
        {
            var intro=Card(parent,"other-modes-overview");
            Text(intro,"BEYOND THE CAMPAIGN","eyebrow");
            Text(intro,"Unlock new encounters as you progress in World Five.", "detail");
            if(!wildlifeStudy)
            {
                Text(intro,"These modes share your World Five progress.", "hint");
                var enter=Button(intro,"Open World Five missions  ›",()=>OpenWildlifeAt(Page.OtherModes),
                    menuView.Phase==MissionFlowPhase.Selection);
                enter.AddToClassList("primary");
                return;
            }
            bool readOnly=menuView.Phase!=MissionFlowPhase.Selection;
            if(readOnly)
                Text(intro,"SAVED BATTLE · Finish the active encounter or claim the result before starting another mode.","hint");
            foreach(var mode in new[]{FrontierMode.Horde,FrontierMode.Pathweave,FrontierMode.WorldCollision})
            {
                var stages=WorldFiveModeExpansion.Stages.Concat(WorldFiveModes.Stages)
                    .Where(x=>x.Mode==mode).ToArray();
                var card=Card(parent,"campaign-panel");
                card.AddToClassList("campaign-choice");
                string name=mode==FrontierMode.Horde?"HORDE":mode==FrontierMode.Pathweave?"PATHWEAVE":"WORLD COLLISION";
                Text(card,name,"section");
                if(mode==FrontierMode.Horde)
                {
                    Text(card,"THE UNBROKEN LINE · SIX WAVES IN ONE BATTLE","detail");
                    Text(card,"Hold the line through six connected waves. Your squad's condition and abilities carry forward.","hint");
                }
                else if(mode==FrontierMode.Pathweave)
                {
                    Text(card,"Your route choices reshape which encounters become available.","detail");
                    Text(card,WorldFiveModeExpansion.Consequence(menuView.Progress),"detail");
                    string path=WorldFiveModes.ChosenPath(menuView.Progress);
                    if(path!=null)Text(card,"PATH CHOSEN · "+path,"campaign-status");
                    else if(menuView.Progress.Missions.ContainsKey(WorldFiveModes.PathEntry))
                        Text(card,"CHOOSE YOUR ROUTE · The outcome is persistent in this profile","campaign-status");
                }
                else
                {
                    Text(card,"Coordinate a larger squad and secure objectives across multiple fronts.","detail");
                }
                int clears=stages.Count(x=>menuView.Progress.Missions.ContainsKey(x.Id));
                Text(card,clears+" / "+stages.Length+" MODE ENCOUNTERS CLEARED","detail");
                var nextPlayable=stages.Select(s=>menuView.Missions.FirstOrDefault(m=>m.Definition.Id==s.Id))
                    .FirstOrDefault(m=>m!=null && m.Available && !m.IsReplay);
                Text(card,nextPlayable!=null
                    ? "NEXT READY · "+MissionName(nextPlayable.Definition.Id)
                    : stages.Any(s=>menuView.Missions.Any(m=>m.Definition.Id==s.Id && m.Available))
                        ? "ALL AVAILABLE ENCOUNTERS CLEARED · REPLAY READY"
                        : "LOCKED · PROGRESS THROUGH WORLD FIVE TO UNLOCK","hint");
                Meter(card,clears,stages.Length);
                // A single recommended encounter keeps this page usable
                // on a phone, while all existing stage choices remain one
                // disclosure away for targeted replays.
                var primaryStage=nextPlayable ??
                    stages.Select(s=>menuView.Missions.FirstOrDefault(m=>m.Definition.Id==s.Id))
                        .FirstOrDefault(m=>m!=null && m.Available);
                if(primaryStage!=null)
                {
                    string nextId=primaryStage.Definition.Id;
                    var deploy=Button(card,
                        (primaryStage.IsReplay?"REPLAY  ·  ":"PLAY  ·  ") + MissionName(nextId) + "  ›",
                        ()=>SelectMission(nextId),!readOnly);
                    deploy.AddToClassList("mode-primary-220");
                }
                bool expanded=expandedModeDetails==mode;
                var details=Button(card,expanded?"HIDE ENCOUNTERS  −":"ALL ENCOUNTERS  +",
                    ()=>expandedModeDetails=expanded? (FrontierMode?)null : mode);
                details.AddToClassList("mode-disclosure-220");
                if(expanded)
                {
                    var stageList=Card(card,"mode-stage-list-220");
                    foreach(var stage in stages)
                    {
                        var mission=menuView.Missions.FirstOrDefault(x=>x.Definition.Id==stage.Id);
                        if(mission==null)continue;
                        var line=Row(stageList);
                        line.AddToClassList("mode-stage-row-220");
                        Text(line,stage.Name,"detail");
                        string status=mission.IsReplay?"CLEARED":mission.Available?"READY":"LOCKED";
                        Text(line,status,"campaign-status");
                        if(mission.Available)
                        {
                            string selectedId=stage.Id;
                            var launch=Button(stageList,
                                mission.IsReplay?"Replay "+stage.Name+"  ›":"Briefing · "+stage.Name+"  ›",
                                ()=>SelectMission(selectedId),!readOnly);
                            launch.AddToClassList("campaign-choice-secondary");
                        }
                    }
                }
                if(mode==FrontierMode.WorldCollision &&
                    stages.All(x=>!menuView.Missions.Single(m=>m.Definition.Id==x.Id).Available))
                    Text(card,"Requires full World Five completion and at least six unlocked squad units.","hint");
            }
            if (showDeveloperTools)
            {
                var next=Card(parent,"other-modes-overview");
                Text(next,"DEVELOPMENT NOTES","eyebrow");
                Text(next,"World Five has 100 authored campaign missions. Other worlds are reserved for future canon-accurate campaigns.","detail");
                Text(next,"PvP is excluded. These modes share the offline battle engine.","hint");
            }
        }

        private void BuildSettings(VisualElement parent)
        {
            var motion = Card(parent);
            motion.AddToClassList("shell-settings-card");
            Text(motion, "GAMEPLAY PREFERENCES", "eyebrow");
            Text(motion, "Battle animations", "section");
            Text(motion, "Reduced motion skips movement and action playback without changing the battle rules.", "detail");
            Button(motion, reducedMotion ? "Reduced motion: ON" : "Reduced motion: OFF", () => {
                reducedMotion = !reducedMotion; PlayerPrefs.SetInt("Ninefold.ReducedMotion", reducedMotion ? 1 : 0); PlayerPrefs.Save();
            });
            var helpLink = Card(parent,"shell-settings-card");
            Text(helpLink, "Help", "section");
            Button(helpLink, "How to play  ›", OpenGuide);
            // An explicit disclosure preserves test profiles and diagnostics
            // without presenting them as competing game modes or save slots.
            var developer=Card(parent,"player-dev-disclosure-220");
            Text(developer,"DEVELOPER OPTIONS","eyebrow");
            var reveal=Button(developer,
                showDeveloperTools?"HIDE DEVELOPER TOOLS  −":"SHOW DEVELOPER TOOLS  +",
                ()=>showDeveloperTools=!showDeveloperTools);
            reveal.AddToClassList("player-dev-toggle-220");
            if(showDeveloperTools)
            {
                Text(developer,"Separate testing profiles are retained; switching never migrates or erases saved progress.","hint");
                if(menuView.Phase==MissionFlowPhase.Selection)
                {
                    if(wildlifeStudy)
                    {
                        Button(developer,"OPEN ORIGINAL PLAYTEST PROFILE  ›",OpenCampaignPrototypeFromHome);
                        Button(developer,"OPEN WORLD FIVE MISSIONS 11–14 STUDY  ›",OpenEncounterVarietyFromHome);
                        Button(developer,"OPEN WORLD FIVE ACT ONE STUDY  ›",OpenActOneFromHome);
                    }
                    else
                    {
                        Button(developer,"OPEN FULL WORLD FIVE CAMPAIGN  ›",OpenWildlifeFromHome);
                        Button(developer,"SWITCH ORIGINAL / TEN-MISSION TEST  ›",OpenCampaignPrototypeFromHome);
                    }
                    if(!worldFiveSlice)
                        Button(developer,"QUICK COMBAT TEST  ›",()=>SelectMission("fixture-mixed"));
                }
                else
                    Text(developer,"Finish or explicitly end the saved battle and claim any result before switching profiles.","hint");
                var tools = Card(developer, "shell-diagnostics-card");
                Text(tools, "PLAYTEST DIAGNOSTICS", "eyebrow");
                var toggle = Button(tools,
                    showDiagnostics ? "Hide diagnostics  −" : "Show diagnostics  +",
                    () => showDiagnostics = !showDiagnostics);
                toggle.AddToClassList("shell-diagnostics-toggle");
                if (showDiagnostics)
                {
                    Text(tools, PlaytestRevision.Id + " · " + PlaytestRevision.Features, "detail");
                    BuildDiagnostics(tools);
                }
            }
        }
        private void BuildGuide(VisualElement parent)
        {
            var help = Card(parent);
            help.AddToClassList("shell-settings-card");
            Text(help, "Battle controls", "section");
            Text(help, "TAP ground to move · TAP a unit to inspect · DOUBLE-TAP an enemy to attack.", "detail");
            Text(help, "Use ABILITY or ULT for special actions, and tap gold objectives when your unit is in range.", "detail");
            Text(help, "Movement stops at walls, occupied spaces, and the arena boundary.", "hint");
            var journey=Card(parent,"playtest-guide-card");
            Text(journey,"YOUR FIRST EXPEDITION","eyebrow");
            Text(journey,"1 · Choose your World Five mission and deploy your squad.","detail");
            Text(journey,"2 · Complete its objective, save rewards, then upgrade your units.","detail");
            Text(journey,"3 · Unlock Horde, Pathweave and World Collision through campaign progress.","detail");
            if (menuView.Phase == MissionFlowPhase.Selection)
            {
                var start=Button(journey,
                    wildlifeStudy?"VIEW WORLD FIVE CAMPAIGNS  ›":"START WORLD FIVE CAMPAIGN  ›",
                    wildlifeStudy?(Action)(()=>Navigate(Page.Battles)):OpenWildlifeFromHome);
                start.AddToClassList("primary");
                var extra=Button(journey,"VIEW EXTRA MODES  ›",
                    ()=>Navigate(Page.OtherModes));
                extra.AddToClassList("campaign-choice-secondary");
            }
            else
                Text(journey,"Your battle or rewards are saved. Finish the battle or claim rewards before starting another mission.","hint");
        }

        private static string AbilityName(AbilitySlot slot) => slot == AbilitySlot.NormalAttack ? "Attack" : slot == AbilitySlot.Main ? "Main ability" : slot == AbilitySlot.Passive ? "Passive" : "Signature";
        private string TargetSummary(TargetPreview preview)
        {
            if (preview?.Effect == null)
                return "No legal target preview";
            var health = preview.Effect.Health;
            var status = preview.Effect.Status;
            string target = DisplayUnitName(preview.TargetId);
            string statusLine = status == null ? "" : (status.Applies
                ? " · " + status.StatusId + " (" + status.StacksAfter + " stack" +
                    (status.StacksAfter == 1 ? "" : "s") + ")"
                : " · " + status.StatusId + " resisted");
            if (health == null) return target + " · " +
                (status == null ? "No effect" : (status.Applies ? "Apply status" : "Status unchanged")) + statusLine;
            int change = health.HealthAfter-health.HealthBefore;
            return target + " · " + (change < 0 ? -change + " damage" :
                change > 0 ? change + " healing" : "No health change") + statusLine +
                "\nHP " + health.HealthBefore + " → " + health.HealthAfter +
                (health.HealthAfter == 0 && health.HealthBefore > 0 ? " · Defeated" : "");
        }
        public static string ObjectiveReadiness(InteractionFailure failure)
        {
            switch (failure)
            {
                case InteractionFailure.None: return "Ready · 1 action";
                case InteractionFailure.ActionSpent: return "Action spent";
                case InteractionFailure.OutOfReach: return "Move closer";
                case InteractionFailure.Obstructed: return "Path blocked";
                case InteractionFailure.IneligibleActor: return "Needs another unit";
                case InteractionFailure.Unavailable: return "Unavailable";
                default: return "Wait for your turn";
            }
        }
        private string AbilityReadiness(BattleActionView action, BattleUnitView actor)
        {
            if (action.Block == ActionBlock.NotPlayerTurn) return "Wait for turn";
            if (action.CanSelect) return action.Slot == AbilitySlot.Signature ? "Ready · once" : "Ready · 1 action";
            switch (action.RuleFailure)
            {
                case AbilityUseFailure.PrimaryActionSpent: return "Action spent";
                case AbilityUseFailure.MainOnCooldown: return "Cooldown: " + actor?.Kit?.MainCooldownRemaining + " turns";
                case AbilityUseFailure.SignatureNotReady:
                    if (actor != null && catalog.Units.TryGetValue(actor.Id, out var unit))
                    {
                        switch (catalog.Kits[unit.KitId].Availability.SignatureRequirement)
                        {
                            case SignatureReadiness.AfterNormalAttack: return "Attack to ready";
                            case SignatureReadiness.AfterMainAbility: return "Main to ready";
                        }
                    }
                    return "Condition needed";
                case AbilityUseFailure.SignatureAlreadyUsed: return "Used this battle";
                default: return "Unavailable";
            }
        }
        private static string CollectionReason(CollectionOffer offer)
        {
            switch (offer.Block)
            {
                case CollectionBlock.InsufficientFragments: return offer.MissingFragments + " more fragments needed";
                case CollectionBlock.MaximumRank: return "Maximum test rank reached";
                case CollectionBlock.NotAtSelection: return "Finish your saved battle first";
                default: return "No upgrade available";
            }
        }
        private static string RejectionReason(BattleInputResult result)
        {
            switch (result.FieldFailure)
            {
                case FieldFailure.IllegalDestination: return "Choose an unoccupied spot inside the battlefield.";
                case FieldFailure.OutOfRange: return "Target is out of range. Move closer first.";
                case FieldFailure.Obstructed: return "Terrain blocks this attack. Find a clear angle.";
                case FieldFailure.BlockedPath: case FieldFailure.PathNotFound: return "There is no clear route to that spot.";
                case FieldFailure.InsufficientMovement: return "No movement remaining for that route.";
                case FieldFailure.InvalidTarget: return "Choose a valid target for this ability.";
                default: return result.InteractionFailure != InteractionFailure.None ? "Move into reach of the objective and keep your action available." : "That action is unavailable. Check your target and remaining action.";
            }
        }
        private static VisualElement Card(VisualElement parent, string extra = null)
        {
            var card = new VisualElement(); card.AddToClassList("card");
            if (extra != null) card.AddToClassList(extra); parent.Add(card); return card;
        }
        private static void BuildMapPreview(VisualElement parent, MissionContent mission, bool compact = false)
        {
            if (!compact) Text(parent, mission.ProceduralCover?"BATTLEFIELD OVERVIEW · VARIABLE COVER":"BATTLEFIELD OVERVIEW", "eyebrow");
            var map = new VisualElement { pickingMode = PickingMode.Ignore }; map.AddToClassList("map-preview");
            if (compact) map.AddToClassList("vmp-scout-map");
            parent.Add(map);
            var bounds = mission.Map.Bounds;
            float width = (float)(bounds.Max.X-bounds.Min.X), depth = (float)(bounds.Max.Z-bounds.Min.Z);
            void Mark(float x, float z, float w, float d, string cls)
            {
                var item = new VisualElement { pickingMode = PickingMode.Ignore }; item.AddToClassList(cls);
                item.style.position = Position.Absolute;
                item.style.left = Length.Percent((x-(float)bounds.Min.X)/width*100);
                item.style.top = Length.Percent(((float)bounds.Max.Z-z-d)/depth*100);
                item.style.width = Length.Percent(w/width*100); item.style.height = Length.Percent(d/depth*100); map.Add(item);
            }
            foreach (var ground in mission.Map.Ground)
                Mark((float)ground.Bounds.Min.X,(float)ground.Bounds.Min.Z,(float)(ground.Bounds.Max.X-ground.Bounds.Min.X),(float)(ground.Bounds.Max.Z-ground.Bounds.Min.Z),"map-slow");
            // The briefing is an authored baseline, not a false prediction
            // of a not-yet-created attempt. Retained cover is guaranteed.
            var previewObstacles=mission.ProceduralCover && mission.Map.Obstacles.Count>=2
                ? mission.Map.Obstacles.Take(mission.Map.Obstacles.Count-1):mission.Map.Obstacles;
            foreach (var obstacle in previewObstacles)
                Mark((float)obstacle.Bounds.Min.X,(float)obstacle.Bounds.Min.Z,(float)(obstacle.Bounds.Max.X-obstacle.Bounds.Min.X),(float)(obstacle.Bounds.Max.Z-obstacle.Bounds.Min.Z),"map-cover");
            if(mission.ProceduralCover)
                Text(parent,"Secondary cover varies when the battle starts.","hint");
            foreach (var objective in mission.Objectives)
            {
                if(objective.Zone != null &&
                    (objective.Kind == ObjectiveKind.Secure ||
                     objective.Kind == ObjectiveKind.RescueAndExtract))
                {
                    var zone=objective.Zone;
                    Mark((float)zone.Min.X,(float)zone.Min.Z,
                        (float)(zone.Max.X-zone.Min.X),(float)(zone.Max.Z-zone.Min.Z),
                        objective.Kind == ObjectiveKind.Secure
                            ? "map-secure-zone" : "map-extraction-zone");
                }
                if(objective.Interaction!=null)
                    Mark((float)objective.Interaction.Point.X-.5f,
                        (float)objective.Interaction.Point.Z-.5f,1,1,"map-objective");
            }
            foreach (var point in mission.Deployment)
                Mark((float)point.X-.2f,(float)point.Z-.2f,.4f,.4f,"map-deploy");
            if (!compact)
            {
                var legend = Row(parent); legend.AddToClassList("vmp-map-legend");
                MapLegendEntry(legend, "DEPLOY", "vmp-key-deploy");
                MapLegendEntry(legend, "COVER", "vmp-key-cover");
                MapLegendEntry(legend, "SLOW", "vmp-key-slow");
                MapLegendEntry(legend, "OBJECTIVE", "vmp-key-objective");
            }
        }
        private static void MapLegendEntry(VisualElement parent, string title, string swatchClass)
        {
            var entry = new VisualElement { pickingMode = PickingMode.Ignore };
            entry.AddToClassList("vmp-legend-entry"); parent.Add(entry);
            var mark = new VisualElement { pickingMode = PickingMode.Ignore };
            mark.AddToClassList("vmp-legend-swatch"); mark.AddToClassList(swatchClass); entry.Add(mark);
            Text(entry, title, "vmp-legend-text").pickingMode = PickingMode.Ignore;
        }
        private Button Primary(VisualElement parent, string label, Action action, bool enabled = true)
        { var button = Button(parent, label, action, enabled); button.AddToClassList("primary"); return button; }
        private static void Meter(VisualElement parent, long value, long maximum)
        {
            var track = new VisualElement(); track.AddToClassList("progress-track"); parent.Add(track);
            var fill = new VisualElement(); fill.AddToClassList("progress-fill");
            fill.style.width = Length.Percent(maximum <= 0 ? 0 : Mathf.Clamp01((float)value / maximum) * 100); track.Add(fill);
        }
        private static void Stat(VisualElement parent, string label, string value)
        { var item = Card(parent, "stat"); Text(item, value, "section"); Text(item, label, "hint"); }
        private void UnitBadge(VisualElement parent, string id, bool apex)
        {
            // Abstract ID badges, not faction emblems or substitutes for locked visual masters.
            var badge = new VisualElement { pickingMode = PickingMode.Ignore }; badge.AddToClassList("unit-badge");
            badge.EnableInClassList("apex-badge", apex); badge.EnableInClassList("faction-b", id.StartsWith("fixture-b-"));
            string shortName=worldFiveSlice?PlayableBondRig.ShortName(id):null;
            badge.tooltip=DisplayUnitName(id);
            Text(badge, shortName??UnitName(id), "badge-id").pickingMode = PickingMode.Ignore; parent.Add(badge);
        }
        private Button Button(VisualElement parent, string label, Action action, bool enabled = true)
        {
            var b = new Button(() => { if (!fatal && !dirty && !suspended && playback == null) Guard(() => { action(); dirty = true; }); }) { text = label };
            b.AddToClassList("game-button"); b.SetEnabled(enabled); parent.Add(b); return b;
        }
        private static VisualElement Row(VisualElement parent) { var row = new VisualElement(); row.AddToClassList("row"); parent.Add(row); return row; }
        private static Label Text(VisualElement parent, string text, string cls) { var l = new Label(text); l.AddToClassList(cls); parent.Add(l); return l; }
        // Combat HUD uses the mission's authored archetype, not a technical
        // instance ID such as ashbound-encounter-forager-1. Other collections
        // continue using the existing general-purpose label.
        private WorldFiveAshboundThreatReadout.Threat BattleEnemyThreat(string actorId)
        {
            if(actorId==null || catalog==null || battleView==null ||
                !catalog.Missions.TryGetValue(battleView.Battle.MissionId,out var mission))
                return null;
            var source=mission.Actors.FirstOrDefault(a=>a.Id==actorId);
            if(source==null)return null;
            return WorldFiveAshboundThreatReadout.TryGet(source.UnitId,out var threat)
                ? threat : null;
        }
        private string BattleActorName(string actorId)
        {
            var threat=BattleEnemyThreat(actorId);
            if(threat!=null)return threat.Name;
            if(actorId!=null&&actorId.EndsWith("-traveler",StringComparison.Ordinal)&&
                battleView!=null&&WorldFiveRouteRecovery.TryNumber(battleView.Battle.MissionId,out _))
                return "Traveler";
            return DisplayUnitName(actorId);
        }

        private string DisplayUnitName(string id)
            =>wildlifeStudy&&id=="fixture-a-5"?"World Five Apex · prototype":
                wildlifeStudy&&id!=null&&id.StartsWith("fixture-b-",StringComparison.Ordinal)?"Transfer prototype "+id.Substring(10):
                worldFiveSlice && PlayableBondRig.TryName(id,out var display)?display:UnitName(id);
        private string DisplayResourceName(string id)
            =>id.StartsWith("fragment-")?DisplayUnitName(id.Substring(9))+" fragments":ResourceName(id);
        public static string UnitName(string id) => id == null ? "—" : id.Replace("fixture-enemy-", "Enemy ").Replace("fixture-a-", "A").Replace("fixture-b-", "B");
        private static string ResourceName(string id) => id.StartsWith("fragment-") ? UnitName(id.Substring(9)) + " fragments" : "Test supplies";
        private string Description(string id)
        {
            if(WorldFiveModeExpansion.TryGetAny(id,out var modeStage))return modeStage.Instruction;
            if(id==WorldFiveFinale.TransferMissionId)return "Provisional faction handoff. Move to the marked reference and stabilize it once. This is not a canonical second-world story mission.";
            if (worldFiveSlice)
            {
                if(WorldFiveRouteRecovery.TryGet(id,out var chapter))return chapter.Instructions;
                if (varietyStudy && WorldFiveEncounterVarietyV2.NewMissionIds.Contains(id))
                    return "Defeat the Ashbound defenders. Their numbers, roles and positioning differ from the last encounter.";
                if (actOneStudy && id == WorldFiveStorySequence.FirstCampaignMissionId)
                    return "Defeat the two Ashbound attackers and reclaim the damaged crossing. " +
                        "Inspect their unusual equipment after the encounter.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[0])
                    return "Approach the marked route point and stabilize it. Follow the gold objective.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[1])
                    return "Use the open or covered approach to stabilize the next route point.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[2])
                    return "Rescue the stranded traveler, then bring them back to the gold extraction zone using your first deployed unit.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[3])
                    return "Move an ally inside the GOLD outlined capture zone and keep the enemy out. Hold for two consecutive rounds. No capture button is needed.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[4])
                    return "Protect the friendly traveler for two rounds. Keep the test threat away from them.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[5])
                    return "Keep at least one squad unit alive through three rounds. No destination is required.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[6])
                    return "Defeat both hostile test proxies. Tap to inspect a target, then double-tap to attack.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[7])
                    return "Move an ally into the GOLD outlined zone and keep enemies out for two rounds. Do not tap to capture.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[8])
                    return "Your first deployed unit must recover the friendly proxy, then return to extraction.";
                if (id == WorldFiveOpeningTenPrototype.MissionIds[9])
                    return "Stabilize the marked point twice. Defeating the threat and surviving two rounds are optional.";
            }
            if (catalog.Manifest.ContentRevision != "fixture-layouts-v3")
                return id == "fixture-mixed" ? "Defeat the enemy. Use either side of the central cover island to approach."
                    : id == "fixture-opening" ? "Stabilize the marked objective. An open center with offset side cover."
                    : id == "fixture-finale" ? "Stabilize the objective. A northern barrier and slow central ground change your routes."
                    : "Stabilize the objective with faction B units. Offset walls create an asymmetric arena.";
            return id == "fixture-mixed" ? "Defeat the enemy. Cover divides two approaches."
                : id == "fixture-opening" ? "Reach and stabilize the marked objective beyond the entry cover."
                : id == "fixture-finale" ? "Advance through staggered cover or the slow central route to stabilize."
                : "Stabilize the marked objective beyond the asymmetric cover.";
        }
        private static string MissionName(string id)
        {
            if(WorldFiveModeExpansion.TryGetAny(id,out var stage))return stage.Name;
            if(id==WorldFiveFinale.TransferMissionId)return "Transfer study · Entry";
            for (int i=0;i<WorldFiveOpeningTenPrototype.MissionIds.Count;i++)
                if (id==WorldFiveOpeningTenPrototype.MissionIds[i]) return "Mission " + (i+1);
            if (id==WorldFiveStorySequence.FirstCampaignMissionId) return "Mission 11";
            if(WorldFiveRouteRecovery.TryNumber(id,out int routeNumber))return "Mission "+routeNumber;
            for (int i=0;i<WorldFiveEncounterVarietyV2.NewMissionIds.Length;i++)
                if (id==WorldFiveEncounterVarietyV2.NewMissionIds[i]) return "Mission " + (i+12);
            return id=="fixture-opening"?"Stabilization":
                id=="fixture-mixed"?"Quick combat":
                id=="fixture-finale"?"Campaign finale":"Faction B: stabilization";
        }
        private void OnDestroy() { if (playback != null) StopCoroutine(playback); field?.Dispose();
            if (rosterStudio != null)
            {
                if (ReferenceEquals(FrontiersPreviewRegistry.Source, rosterStudio))
                    FrontiersPreviewRegistry.Source = null;
                rosterStudio.Dispose();
            }
            if (settingsGearTexture != null) Destroy(settingsGearTexture); }
    }
}
