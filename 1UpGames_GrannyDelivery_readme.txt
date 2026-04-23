Readme
1. Starting Scene: MainMenu

2. How to Play:
The player is spawned outside of their house. The object of the game is to deliver various packages to the town's grannies and use the earned money to purchase a puppy. The player moves around with WASD keys (or controller movement) and initiates a pickup by walking up to a pickup point (mailbox) and hitting 'E'. This brings up a map that allows the user to select a delivery option and location. Once the user selects which delivery to begin, they are directed towards the proper granny's house. The deliverable appears by the pickup point, and the delivery is started by pressing 'E'. To complete the delivery, the player hits 'E' to drop the deliverable in the granny's front yard, and is rewarded a certain amount of money based on the timing and quality of the delivery. The player may encounter bullies along their route, who will chase the player down and steal their money if they are reached. To avoid the bullies, the player should stay out of their field of vision and try to outrun the bullies or hide from them. To assist the player in their deliveries, there are some shops the player can purchase temporary and permanent powerups from. 

3. Contribution:
Michael Halpin
Scripting part:
NPCS functionality
	- Skinner.cs
	- Spawnser.cs
	- Wanderer.cs
Menus/UI
	- MainMenuParralax.cs
	- MenuController.cs
	- Pause.cs
Minimap functionality
	- MinimapCam.cs
	- MinimapFollow.cs
	- MinimapIcon.cs
Full map functionality
	- PathGenerator.cs
Player Controller
	- PlayerFootstepsHandler.cs
	- BaseHumanoid.cs

Non-Scripting Part:
Added all pixel art items/assets, including icons to display on the minimap for all targets, player,
enemies, and delivery types. Also included and created basic shapes that server as containers/outlines
for our UI components - for example the main menu, pause menu, delivery complete popup. Added the legend
to the full map. Added the path to the delivery target on the full map when a delivery is in progress.
Added player movement sounds including different sounds based on the surface. Added the UI button animation
and the states between them. Created prefabs for sidewalks NPCs use to move throughout the map more
effectively. Updated scaling with some UI screens and the map displays. Adjusted the navmesh and layers
so enemies, NPCs, and the player can all use them appropriately. Created multiple layers and orders for
the full map and minimap to display icons and markers to the user simultaneously. Added icons for
the fullmap to go with the minimap markers on each pre fab.

Sydney Morisoli
Scripting part:
Shop functionality - 
	- ShopData.cs 
	- ShopItem.cs 
	- ShopItemUI.cs
	- ShopManager.cs 
	- OpenShop.cs 
	- CloseShop.cs
Player spawn point - 
	- PlayerSpawn.cs
Added purchase functionality to PlayerWallet and implemented item functionality (edited these existing scripts):
	- PlayerWallet.cs
	- PlayerMovementRootMotion.cs
Created initial script for triggering item pickup from mailbox - 
	- DeliverablePickup.cs
Created dumpster prefab and scripting for digging through trash for items/money
	- TrashSearcher.cs
	- Interactor.cs (edited)
Created overworld music, edited bully audio to fade out when the overworld music starts up
	- BullyMusicManager.cs (edited)
	- BullyAI.cs (edited)

Non-Scripting Part:
- Created initial WorldMap scene/layout and scaled as needed.
- Filled out WorldMap as we progressed, added parks, more city buildings, and bus stops to make the world more populated
- Created Prefabs for PickupPoint, the shop buildings (PetShop, WeaponsShop, PowerUpShop). 
- Created UI shop popups when trigger point was reached (door of each store).
- Composed Overworld theme via Ableton Live, integrated into WorldMap scene to loop constantly 


Xi Xia
Scripting part:

BullyAI:
Variables definition;
Start(); 
State machine for patrol, intercept, flee, and Search; 
All update functions related to each state; 
SuperBully-related;
Helper functions(setNextWaypoint, Brake, and StealBack)

BullyMusicManager:Everything

FieldOfView:Everything

PlayerWallet:LoseMoney function

TrashSearcher: Pity system to boost unlucky player loot chance

DeliveryRewardCalculator: Rewrite game economy

DeliveryZones: Player prompt to drop the package

DeliveryService: grace period after completing a delivery

Non-Scripting part:
Bully and SuperBullyNavMesh Agent setting and Animation, 
Bully and SuperBully characters, 
Bully detection music, 
Parked cars and Trees,
Bug fix for all toe-stubbing tiles,
Balance game economy,
Bully-related carousel,
Code review, testing and debugging.


Dev Patel
Scripting part:
- ThirdPersonCamera.cs 
	- built orbit camera system inspired by a Roblox-style camera StackOverflow reference. Added wall collision via spherecast, vertical smoothing to prevent bobbing, and right-click to rotate controls
	- added logic to rotate camera toward active delivery target on spawn
- Hotbar and Items
    - InventoryHotbarHUD.cs - hotbar UI which allows players to switch and use itesms from hotbar, also updated to scale dynamically with screen size 
    - FirecrackerDeployed.cs - handles firecracker throw behavior and scares nearby bullies on explosion
    - ShopItem.cs - edited to support item usage through hotbar
    - ShopManager.cs - edited to connect shop purchases to hotbar inventory
- Player
    - PlayerWallet.cs
    - PlayerMovementRootMotion.cs - edited to support item usage and camera orbit input
	- PlayerCameraController.cs - handles the camera-relative player movement direction (refactored out of PlayerMovementRootMotion)
    - PlayerSpawn.cs - edited to support camera and player initialization
- AI
    - BullyAI.cs - added scared state implementation for bullies
- DeliverySession.cs - connected delivery completion to wallet reward and updated HUD to display money amount
- DeveloperMenu.cs - added in-game developer menu to adjust money and speed for testing
- VendingMachine.cs - implemented vending machine interactable that hooks into the existing shop system to display purchaseable items
- GiftBoxOpener.cs - created gift box prefab system that randomly awards either a Speedy Soda or Firecracker to the player on interaction, then it destroys itself
- Interactor.cs - edited to extend interaction system to support GiftBoxOpener

Non-Scripting Part:
- Created icons for Speedy Soda and Firecracker items. Added firecracker explosion animation and sound effect. Added money amount to HUD and created developer menu panel.
- Placed vending machines and gift boxes throughout the WorldMap. Imported and configured gift box 3D assets as prefabs with the right colliders and interaction components

Michael Klein

Scripting Part: 
- Finite State Machine: I implemented a FSM that is used through the application.
	- StateManager.cs
	- IState.cs
	- StateContext.cs

- Player Movement : I implemented player movement using root motion.  Movement is managed in states.
	- PlayerMovementRootMotion.cs
	- PlayerInputMovementHandler.cs
	- NormalPlayerMovementState.cs
	- RollPlayerMovementState.cs
	- SkateboardPlayerMovementState.cs
	- PlayerAnimatorUtil.cs

- Stamina: I implemented a stamina system
	- PlayerStamina.cs
	- StaminaBar.cs

- Item Pickup / drop : I implemented delivery item pickup and drop mechanics.  I was unable to find a free pickup animation that looked good with our character, so I used IK and interpolation to translate and rotate hands for a smooth pickup/drop.  Since pickup consists of a sequence of steps and because I anticipated that this would be used for other entities (such bullies), I implemented a behavior tree.  It is worth noting that pickup for bullies is not currently supported due to time constraints.
	- ActorBehaviors.cs
	- Behavior.cs
	- BehaviorTree.cs
	- Blackboard.cs
	- CompositeNode.cs
	- SelectorNode.cs
	- SequenceNode.cs
	- IIKNode.cs
	- Node.cs
	- NodeStatus.cs
	- CalcTargetPosAndRotFromCarryPose.cs
	- DisablePlayerMovementInputTask.cs
	- IsCarryableWithinCarriorReachTask.cs
	- LiftCarryableToCarryAnchor.cs
	- MoveAgentToPositionTask.cs
	- PickClosestCarryPoseTask.cs
	- PlaceHandsOnCarryPoseTask.cs
	- ReleaseCarryableTask.cs
	- ResetHandsTask.cs
	- RotateToTargetDirectionTask.cs
	- Carrior.cs
	- Carryable.cs
	- CarryPose.cs
	- DropResult.cs

- Delivery Lifecycle: I implemented the lifecycle of a delivery, end to end.  This includes delivery generation, the start of deliveries, the cancelling of deliveries, and the completion of deliveries.
	- DeliveryGenerator.cs
	- DeliveryHelper.cs
	- DeliveryItemSpawner.cs
	- DeliveryItemType.cs
	- DeliveryModel.cs
	- DeliveryRewardCalculator.cs
	- DeliveryService.cs
	- DeliverySessions.cs
	- DeliveryStatus.cs
	- DeliveryZone.cs
	- DeliveryZonePicker.cs
	- Difficulty.cs
	- DifficultyCalculator.cs
	- PickupPoint.cs
	- TimeLimitCalculator.cs
	- DeliveryOptionsDisplayable.cs
	- DeliveryInfoPanel.cs
	- DeliveryOptionCard.cs
	- DeliveryOptionsDialog.cs
	- DeliveryCompletedDialog.cs
	- DeliveryTimerDisplay.cs
	- Displayer.cs
	- IDisplayable.cs
	- DeliveryOptionsDisplayable.cs

- Delivery Item Effects: I implemented effects onto the player depending on the type of delivery completed. These effects include moving slower while carrying a heavy item, preventing the player from dropping an item if its considered fragile, and failing a delivery if the item expires once the delivery time completes.
	- IDeliveryItemEffect.cs
	- PreventPlayerDropDeliveryItemEffect.cs
	- SlowPlayerDeliveryItemEffect.cs

- Grannies: I leverage a custom FSM State Machine to control granny behavior.  Grannies simply alternate between a move to way point state and an idle state.  Grannies move on a 'Granny' navmesh (located in the yards of their house).
	- GrannyAI.cs
	- IdleState.cs
	- NavigateToWaypointState.cs

- Rating system: I implemented a rating system.  The player can lose 1 star in their rating if they cancel their delivery or fail to deliver the item before it expires.
	- RatingDisplay.cs
	- RatingService.cs

- UI: I implemented a few UI related managers that will allow for programmatic display of different UI components.  I also implemented controller support for those UI components as well.  Not all UI components, such as the shop interfaces, pause screen, and main menu leverage this.  This will be something that is continued to be worked on after alpha.
	- DialogManager.cs
	- CarouselManager.cs
	- ToastService.cs
	- INavigatable.cs
	- ISubmittable.cs
	- Carousel.cs
	- NotificationDialog.cs
	- Toaster.cs
	- YesNoDialog.cs

- Full Map: I implemented a map toggle feature that would display the full map to the player.
	- MapDialog.cs
	- PlayerInputMaptoggleHandler.cs

- Interactions: Implemented an interaction system.  If interactor approaches interactable, a button hint will be displayed to the player. This is currently used for picking up delivery items and toggle delivery options via the mailbox.
	- PlayerInputInteractionHandler.cs
	- Interactable.cs
	- Interactor.cs
	- ButtonHint.cs

- Miscellaneous
	- GameContext.cs => Static singleton that exposes services for easy access throughout project. 
	- TimerService.cs
	- StopwatchService.cs
	- ParticleService.cs

- Events: I implemented a custom event bus (GameEventBus).  I also created all events and emitted them throughout the codebase.
	- GameEvent.cs
	- GameEventBus.cs
	- CameraRotationFinishedEvent.cs
	- CameraRotationStartedEvent.cs
	- CarouselClosedEvent.cs
	- CarryablePickedUpEvent.cs
	- ClearBoundaryEvent.cs
	- DeliveryCompletedEvent

- Tutorial: I implemented the tutorial.   The tutorial is an event driven state machine.  
	- TutorialManager.cs
	- TutorialStateManager.cs
	- TutorialBoundary.cs
	- TargetDestination.cs
	- TutorialInstructionPanel.cs
	- ITutorialStep.cs
		- ConfirmLeaveTutorialStep.cs
		- DisplayBullyTutorialCarouselStep.cs
		- DisplayPhaseOneDialogTutorialStep.cs
		- DisplayPhaseTwoDialogTutorialStep.cs
		- DisplayPhaseThreeDialogTutorialStep.cs
		- DropDeliverableInDeliveryZoneStep.cs
		- EnterGateTutorialStep.cs
		- InteractWithMailboxStep.cs
		- MoveToTargetLocationTutorialStep.cs
		- OpenMapTutorialStep.cs
		- PickupPackageTutorialStep.cs
		- PurchaseSodaTutorialStep.cs
		- RollTutorialStep.cs
		- RotateCameraTutorialStep.cs
		- RummageTrashTutorialStep.cs
		- SprintTutorialStep.cs
		- TransportDeliverableTutorialStep.cs
		- UseSodaTutorialStep.cs

- Scene Management and Transitions: I implemented a SceneController that allows for smooth scene transitions.  When the scene is changed, the display will fade out, change scenes, then fade in.
	- SceneController.cs
	- SceneFade.cs

Non-Scripting Part:
- Built/Prefabbed Granny Houses
- Built Roads and Sidewalks
- Added WorldMap and Delivery Start and End Pins
- Scaled UI canvases
- Built Tutorial scene
- Built Diary scene
- Built Post tutorial scene
- Built Animation Controllers for Player, Scene Fade, Grannies, and multiple UI components.
- Built Animations for Scene Fade and multiple UI components

4. External Assets:

World Building Assets
- POLYGON - Sampler Pack - Art by Synty
	- Creator: Synty Studios
	- Link: https://assetstore.unity.com/packages/3d/environments/polygon-sampler-pack-art-by-synty-207048
	- Assets: Buildings, Roads, Granny Houses and Yards, Mailbox, Cars, Vegetation, Trash Cans, Wagons, Bus Stops, Fencing, Milkshake Deliverable, Bottle Deliverable, Fruit Basket Deliverable
- Low Poly Wooden Crate
	- Creator: Aegis
	- Link: https://assetstore.unity.com/packages/3d/props/industrial/low-poly-wooden-crate-308305
	- Assets: Wooden Crate Deliverable
- Vending Machines - Lowpoly 3D Pixel Art Pack
	- Creator: F____ Up Design
	- Link: https://assetstore.unity.com/packages/3d/props/vending-machines-lowpoly-3d-pixel-art-pack-308759
	- Assets: Vending Machine
- Christmas Pack
	- Creator: ithappy
	- Link: https://assetstore.unity.com/packages/3d/environments/fantasy/christmas-pack-free-low-poly-3d-models-pack-348354
	- Assets: Gift Boxes
- Cartoon FX Remaster Free
	- Creator: Jean Moreno
	- Link: https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565
	- Assets: Magic Poof Particle Effect
	- Notes: This has been disabled in the final build.
- Skateboard Animated (Cartoonic)
	- Creator: SR Studios Kerala
	- Link: https://assetstore.unity.com/packages/3d/vehicles/skateboard-animated-cartoonic-225277
	- Assets: Magic Poof Particle Effect
	- Notes: This has been disabled in the final build.

Character Assets
- Kids characters for Survival
	- Creator: Sigmoid Button Assets
	- Link: https://assetstore.unity.com/packages/3d/characters/kids-characters-for-survival-241811
	- Assets: Player, Bully, Super Bully
- 3D Character #010 - Old Woman - Animated - Low Poly - FBX
	- Creator: Puxxe Studio
	- Link: https://assetstore.unity.com/packages/3d/characters/3d-character-010-old-woman-animated-low-poly-fbx-210140
	- Assets: Granny
- POLYGON - Sampler Pack - Art by Synty
	- Creator: Synty Studios
	- Link: https://assetstore.unity.com/packages/3d/environments/polygon-sampler-pack-art-by-synty-207048
	- Assets: Sidewalk NPCs

Animation Assets
- Kids characters for Survival
	- Creator: Sigmoid Button Assets
	- Link: https://assetstore.unity.com/packages/3d/characters/kids-characters-for-survival-241811
	- Assets: Bully Animations (Walk, Slow Run, Fast Run), Player Animations (T-Pose, Walking, Running, Happy Idle, Sprinting Forward Roll, Stand to Roll), NPC Animations (Idle, Walking, T-Pose)
- Kids characters for Survival
	- Creator: Sigmoid Button Assets
	- Link: https://assetstore.unity.com/packages/3d/characters/kids-characters-for-survival-241811
	- Assets: Bully Animations (T-Pose, Idle)
- 3D Character #010 - Old Woman - Animated - Low Poly - FBX
	- Creator: Puxxe Studio
	- Link: https://assetstore.unity.com/packages/3d/characters/3d-character-010-old-woman-animated-low-poly-fbx-210140
	- Assets: Granny Animations (Idle, Walking, T-Pose)

UI Assets
- VT323
	- Creator: Peter Hull
	- Link: https://fonts.google.com/specimen/VT323?preview.script=Latn
	- Assets: VT323-Regular SDF
- Pixel Town Parallax Background
	- Creator: Digital Moons
	- Link: https://digitalmoons.itch.io/pixel-town
	- Assets: Main Menu Background
- Map Icons
	- Creator: Michael Halpin
	- Link: n/a
	- Assets: Map Icons

Sound Assets
- Overworld Theme
	- Creator: Sydney Morisoli
	- Link: n/a
	- Assets: Overworld Music
- Anime Encounter #2
	- Creator: Sirkoto51
	- Link: https://freesound.org/people/Sirkoto51/sounds/347814/
	- Assets: Bully Encounter Music
- Crumble Paper SFX
	- Creator: Mrstokes302
	- Link: https://pixabay.com/sound-effects/film-special-effects-crumble-paper-sfx-429190/
	- Assets: Trash crumble sound
	- Notes: Shortened via Audacity
- Footsteps Mini Sound Pack
	- Creator: MGWSoundDesign
	- Link: https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-mini-sound-pack-307682#description
	- Assets: Footsteps
- Simple Whoosh
	- Creator: DRAGON-STUDIO
	- Link: https://pixabay.com/sound-effects/film-special-effects-simple-whoosh-382724/
	- Assets: Player roll sound
	- Notes: Shortened via Audacity
- Firecracker (Corsair 4)
	- Creator: freesound_community
	- Link: https://pixabay.com/sound-effects/film-special-effects-firecracker-corsair-4-95046/
	- Assets: Firecracker sound