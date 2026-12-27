# **ZEPHYR'S MENU CLEANER**
### (QUICK ACCESS UPDATE)


## **ABOUT**
**QoL MOD** focused on cleaning up and adding data-driven ways to sort and organize buttons added by other mods. This is currently limited to the **Difficulty Selection**, **Chapter Selection**, **Title Screen** and **Save Slot Selection** screens, but will later on allow the creation and customization of layers and levels.

## **FEATURES**

### MAKES MODS FIT TOGETHER AS IF IT WERE INTENDED
Lots of mod creators don't take the time to make their additions to the main menu look pretty and organized -which is fine-, but it can get annoying over time, so every added button now gets sorted into a list with a scroll bar!

![clean difficulties](https://i.ibb.co/qYHhs6ND/difficulties.png)

### QUICK ACCESS BUTTONS ON THE TITLE SCREEN, SOURCED ETHICALLY!
A simple yet incredibly useful feature, speeding up menu navigation and allowing you to quickly get to where you want to go.

![quick access](https://i.ibb.co/Wv2MMsNk/quickaccess.png)

This feature currently includes:
* The Cyber Grind
* Plugin Configurator
* Sandbox
* Angry Level Loader
* Configgy
* ULTRAROGUE
* ULTRASKINS GC

Do contact me if you have any suggestions for more shortcuts!

### PREVENTS THE ACCUMULATION OF NEW BUTTONS FROM ENDING UP OFF SCREEN
When installing larger modpacks, buttons on the **Chapter Select** screen may end up past the borders of the game window. This mod adds a scroll bar to fix that issue, while allowing mod creators to sort them however they want!

![clean chapters](https://i.ibb.co/cctjNgbr/chapters.png)

### [W.I.P.] EASIER ACCESS TO CUSTOM CAMPAINS
It often is annoying to need to go into Plugin Config, Angry Level Loader, Configgy or to switch Save Slots just to switch between campains, which is why I'm working on implementing ways to move all of those into a "Custom Chapters" sub-menu!

*Note: This currently only includes Billion Nemesis, more will be added over time*

### [OPTIONAL] IGNORE UNRELEASED CONTENT FOR IN-GAME RANKING
You can tell the game to ignore unreleased levels when giving chapters a rank. By extension, it also lets you have a rank on the difficulty itself once every level has been played at least once for that difficulty.

![finished ranking](https://i.ibb.co/dsvXnnYp/ranking.png)

## **"HOW DO I TWEAK THE VALUES OF THIS MOD?"**
### **It's quite simple:**

Just head into the mod's settings through PluginConfigurator and click the big **"Open CONFIG Folder"** button.

Once there, just open any JSON file and edit the values!

## **"HOW DO I USE THIS FOR MY OWN MOD?"**

### **Easy solution:**

Contact me directly via discord! (zephyroff)

I'm open to working with you to add support for your mod natively

### **Slightly less easy solution:**
*(I'll make a wiki page for this eventually)*

It's really easy to add your own config files to your mod, as you don't need to add this mod as a dependency.

All you need to do is create json files in the same directory as your mod's .dll!
### JSON FORMAT
Your file's name needs to follow the format **[name].[screen].json**.
* [**name**]: name of your file, can be anything you want
* [**screen**]: tag used to tell the game which screen is being sorted. Can be either "**difficulties**", "**chapters**" or "**saveslots**"

*For example, "**example.difficulties.json**" would modify the difficulty selection screen, while "**example2.chapters.json**" would modify the chapter selection screen and "**example3.saveslots.json**" would modify the save slot selection screen.*

From there, the format is always the same:

![clean chapters](https://i.ibb.co/jkSTsNbR/template.png)

(You can find this template in the mod files)

## **HOW DOES IT WORK?**
### LOADING
The mod looks in the directory of every loaded mod for JSON files with the naming scheme detailed above, and combines all of them into one big shared list. This allows anyone to simply add a JSON (with the right format) to their mod files to add support for this mod.

The JSON files added by other mods ***only need to contain the content that they want to sort***, and don't need to include every single option.

### SORTING

In game, the mod checks every active button in the respective menus.

For each existing button, the mod tries to match the name of those buttons with the entries in JSON files (not case sensitive). If it does, it will be sorted accordingly, otherwise that button is put at the bottom of the list.

The mod also checks if its name *contains* (not case sensitive) one of the entries as a failsafe.
For example, if a JSON contains the entry "test" and a button is named "TEST DIFFICULTY", it will still be sorted accordingly.

In the case of duplicate entries, the mod will simply sort it according to the mod that was loaded last. *Entries from this mod will always be overriden, rather than being dependant on loading order.*

If you have any further questions, feel free to [contact me directly](#contacts)!

## **PRE-SUPPORTED MODS**
* **DIFFICULTY SELECTION**
  * [Billion Difficulty](https://thunderstore.io/c/ultrakill/p/BillyMod/BillionDifficulty/)
  * [Savage Difficulty](https://thunderstore.io/c/ultrakill/p/whyis2plus2/Savage_Difficulty/)
  * [Bananas Difficulty](https://thunderstore.io/c/ultrakill/p/bananastudio/BananasDifficulty/)
  * [ULTRAPAIN: Refueled](https://thunderstore.io/c/ultrakill/p/Kritzmaker/ULTRAPAIN_Refueled/)

* **CHAPTER SELECTION**
  * [ULTRAROGUE](https://thunderstore.io/c/ultrakill/p/bananastudio/ULTRAROGUE/)
  * [Angry Level Loader](https://thunderstore.io/c/ultrakill/p/EternalsTeam/AngryLevelLoader/)

* **CUSTOM CHAPTERS**
  * [Billion Nemesis](https://thunderstore.io/c/ultrakill/p/BillyMod/BillionNemesis/)
  
* **MAIN MENU**
  * [Angry Level Loader](https://thunderstore.io/c/ultrakill/p/EternalsTeam/AngryLevelLoader/)
  * [Configgy](https://thunderstore.io/c/ultrakill/p/Hydraxous/Configgy/)
  * [ULTRASKINS_GC](https://thunderstore.io/c/ultrakill/p/bobthecorn/ULTRASKINS_GC/)
  * [ULTRAROGUE](https://thunderstore.io/c/ultrakill/p/bananastudio/ULTRAROGUE/)
  * [StrayMode](https://thunderstore.io/c/ultrakill/p/plonk/StrayMode/)
  * [ULTRASTATS](https://thunderstore.io/c/ultrakill/p/AtomSmasher/ULTRASTATS/)

* **SAVE SLOTS MENU**
  * [StrayMode](https://thunderstore.io/c/ultrakill/p/plonk/StrayMode/)
  * [Masquerade Divinity](https://thunderstore.io/c/ultrakill/p/Maranara/Masquerade_Divinity/)

Any mod that isn't listed here will be placed at the bottom of their respective menus (unless support is added on their end).

# **CONTACTS**
### Any bugs to fix or feature requests? Hit me up on DISCORD!

DM/Ping me in the Newblood server, or join my server and make a report there!
**Username: zephyroff**\
**Server: https://discord.gg/KcsjvKa6jw**
