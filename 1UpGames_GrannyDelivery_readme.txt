Readme
1. Main Scene: WorldMap

2. How to Play:
The player is spawned outside of their house. The object of the game is to deliver various packages to the town's grannies and use the earned money to purchase a puppy. The player moves around with WASD keys (or controller movement) and initiates a pickup by walking up to a pickup point (mailbox) and hitting 'E'. This brings up a map that allows the user to select a delivery option and location. Once the user selects which delivery to begin, they are directed towards the proper granny's house. The deliverable appears by the pickup point, and the delivery is started by pressing 'E'. To complete the delivery, the player hits 'E' to drop the deliverable in the granny's front yard, and is rewarded a certain amount of money based on the timing and quality of the delivery. The player may encounter bullies along their route, who will chase the player down and steal their money if they are reached. To avoid the bullies, the player should stay out of their field of vision and try to outrun the bullies or hide from them. To assist the player in their deliveries, there are some shops the player can purchase temporary and permanent powerups from. 

3. Known Problem areas:
Some minor bugs with the grannies' canes not following them. Still need to smooth out some of the UI screens and create win/lose condition UI popups.

4. Contribution:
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

Non-Scripting Part:
Created initial WorldMap scene/layout and scaled as needed. Created Prefabs for PickupPoint, the shop buildings (PetShop, WeaponsShop, PowerUpShop). Created UI shop popups when trigger point was reached (door of each store).


Xi Xia
Scripting part:

BullyAI:
Variables definition;
Start(); 
State machine for patrol, intercept, and flee; 
All update functions related to each state; 
Helper functions(setNextWaypoint and Brake)

BullyMusicManager:Everything

FieldOfView:Everything

PlayerWallet:LoseMoney function

Non-Scripting part:
Bully NavMesh Agent setting and Animation, 
Bully character, 
Bully detection music, 
Parked cars and Trees


Dev Patel
Scripting part:
- ThirdPersonCamera.cs 
	- built orbit camera system inspired by a Roblox-style camera StackOverflow reference. Added wall collision via spherecast, vertical smoothing to prevent bobbing, and right-click to rotate controls
- Hotbar and Items
    - InventoryHotbarHUD.cs - hotbar UI which allows players to switch and use itesms from hotbar 
    - FirecrackerDeployed.cs - handles firecracker throw behavior and scares nearby bullies on explosion
    - ShopItem.cs - edited to support item usage through hotbar
    - ShopManager.cs - edited to connect shop purchases to hotbar inventory
- Player
    - PlayerWallet.cs
    - PlayerMovementRootMotion.cs - edited to support item usage and camera orbit input
    - PlayerSpawn.cs - edited to support camera and player initialization
- AI
    - BullyAI.cs - added scared state implementation for bullies
- DeliverySession.cs - connected delivery completion to wallet reward and updated HUD to display money amount
- DeveloperMenu.cs - added in-game developer menu to adjust money and speed for testing

Non-Scripting Part:
Created icons for Speedy Soda and Firecracker items. Added firecracker explosion animation and sound effect. Added money amount to HUD and created developer menu panel.