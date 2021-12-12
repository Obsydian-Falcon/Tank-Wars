TANK WARS README
Wilson and Dauphin. Copyright 2021

Authors: Camron Wilson & Walker Dauphin
Fall Semester 2021
CS 3500


+----------------------------+
|	  TANK WARS!         |	
+----------------------------+
	    v.3.3.2

INDEX:
-----------------------------

++++++++++++++++++++++++++++++++++
PART I: CLIENT-SIDE DEVELOPMENT
++++++++++++++++++++++++++++++++++
DESIGN DECISIONS OVERVIEW: Line 46
MODEL DECISIONS: Line 64
VIEW DECISIONs: Line 97
CONTROLLER DECISIONs: Line 125
EXTRA FEATURES: Line 215 ***VERY EXCITING AND INNOVATIVE STUFF, READ FIRST***

++++++++++++++++++++++++++++++++++
PART II: SERVER-SIDE DEVELOPMENT: 
++++++++++++++++++++++++++++++++++
DESIGN DECISIONS OVERVIEW PT II: Line 251
MODEL DECISIONS II: Line 264
VIEW DECISIONS II: Line 293
CONTROLLER DECISIONS II: Line 347

++++++++++++++++++++++++++++++++++
	   CONCLUSIONS
++++++++++++++++++++++++++++++++++
CONCLUSIONS: Line 375

-----------------------------

++++++++++++++++++++++++++++++++++
PART I: CLIENT-SIDE DEVELOPMENT
++++++++++++++++++++++++++++++++++


DESIGN DECISIONS
-----------------------------
The decisions regarding design for this project were varied. Though, the majority of the decisions made 
were based on one of three categories: Model, View, and Controller. For example, when considering how 
to register a keypress, a decision was made to keep the concern of registering the key within the controller
rather than having it done in the View. There were other decisions made that fell into the category of 
whim or creativity rather than MCV. Those decisions are discussed further below.

Since we were working in tandem with MVC design standards, several projects were created to represent the
respective aspects of MVC.

The Models project is concerned with the model feature of our code.

The DrawingPanel and TankWarsGame projects both handled view concerns.

The GameController class was made to handle the controller concerns of the solution.
-----------------------------

MODEL DECISIONS
-----------------------------
Early on, it was decided that the Model aspect of the project would be handled within the Model project.
The project contains a multitude of classes. Varying from the game world itself to powerups, beams, and
animations; the Model project handles the assets that are not only be used to create the game's world 
but contribute to the playing of the game.

Firstly, each class in models (save for BeamAnimation, World, and DeathAnimation) is made to be a JsonObject.
This way, each object can be sent as JSON to the server and the server can send back matching JSON fields to 
be interpreted by the client. 

The most influential class within Models is the "World" class. This class contains multiple fields as
well as several dictionaries in order to keep track of how many tanks, powerups, walls, projectiles, and
beams are on the screen at any given moment. This class is what allows the view to show the correct
data when it's supposed to be shown. The decision to have dictionaries for the JSON objects contained
within the view is one made for organization purposes. We decided that if the World class would keep track
of all JSON objects, then classes that made use of these objects could just call on an instance of 
"World". Thusly, code repetition regarding JSON objects is effectively cut to a minimum and allows for 
optimal and efficient referencing.

Dictionaries are the set of choice within the World class because they allow for the quick collection
of values given a certain key. Also, since they are also iterable, they lend themselves nicely to 
the OnPaint method of the DrawingPanel class.

At first, each class was fitted with multiple getters and setters for fields such as direction, health, and
location. However, we decided midway through development to replace these getters and setters with discrete
properties instead, thus increasing the readability and efficiency of our code.

Each class in the Model project is simple. An object defined through a few private variables, a constructor,
and a few properties. These design decisions were made because not only were they sensible and efficient,
but easy to implement and debug.
--------------------------------

VIEW DECISIONS
--------------------------------
The view is captured within the DrawingPanel and TankWarsGame projects. The following text will discuss the
decisions made for TankWarsGame followed by decisions for DrawingPanel.

TankWarsGame is a Windows Form that acts as the primary GUI for the player. The form is made to contain a 
menu inspired by the one shown in class and provided by Professor Kopta. This menu (going left to right)
contains: A server label followed by a server textbox; A player name label followed by a player name 
textbox; and finally a connect button followed by a help button. The connect button allows the player
to connect to the server placed within the server text box. Meanwhile, the help button shows a help menu. 
This menu consists of text explaining the controls of the game.

Under this menu bar is a space for the game, made to be slightly larger than the 900x900 game window.

Regarding DrawingPanel. This aspect of the view was revised several times throughout development in 
order to not only draw what was needed but for extra features as well. The initial build of the 
class was based on code gleaned from the Examples Repository. Our initial code adds extra foreach
loops within OnPaint to draw the background and walls. As our code advanced, we added code to draw 
tanks, projectiles, and beams. 

Each of these loops makes use of complimenting drawer methods tailored for each of the JSON objects. 
Within the DrawingPanel class, there are global variables to represent images for our JSON objects. We set
these images within the constructor as well alongside specific tank colors. This allows the DrawingPanel
to parse a file path once per program run instead of once every frame. Within the drawing panel, global 
variables for the background and "farBackground" also exist. These are also instantiated within the
constructor to cut down on parsing time for those objects.
--------------------------------

CONTROLLER DECISIONS
--------------------------------
On the networking end of things, the controller makes use of the provided .dll from Professor 
Kopta. Originally, the program utilized the PS7 networking controller, but due to some stability 
issues, the decision was made to use the Kopta controller.

Three delegates are within the GameController. One to handle server updates, one to handle 
server/client connections, and a third to handle errors. Within the TankWarsGame.cs file, there 
are several methods made to correspond with these delegates. The OnFrame method invalidates the  
form and updates the controller of this change. Thus allowing for the DrawingPanel to redraw
with each frame. The HandleConnected method sends player name information. Finally, the ShowError 
method produces a dialog box if a server connection is not established and re-enables the 
connection buttons so the user may try to connect again.

The GameController is therefor in constant communication with the form, receiving updates from 
the server and sending changes from the client back to the server. We choose to use delegates in
the GameController to allow non-recursive referencing between the controller and the form. This
way, the form can always be communicating to the controller without the need for a "hard" reference.

Included within the GameController are several private variables and methods. WorldSize and playerID
are self-explanatory. MovingPressed and mousePressed are two booleans that work as compliments to 
several methods. The two work in conjunction with the mostRecenctlyPressed and firingState global strings.
Altogether, the four variables work in conjunction with several methods to track mouse movement,
record which mouse buttons are pressed, set a firing state ("main" or "alt"), and keep track of which 
keys are pressed.

HandleMoveRequest, CancelMoveRequest, HandleMouseMovement, HandleMouseRequest, and CancelMouseRequest.
These are the methods that work in tandem with the controller's instance variables to consistently
track and record mouse movements and key presses.
      
Before we can explain these methods, we must first explain the design choices behind "movements". 
"Movements" is an ArrayList within the GameController that records the most recently pressed key.
The array makes use of the "mostRecentlyPressed" boolean to help it along. We chose an ArrayList
because of its simplicity. At first, we tried using a stack to record the latest keypress
from a user. However, having the stack pop a direction only to push another direction would sometimes 
result in lagging movement.

We found out the cause of this lag was that if we pushed a direction (by pressing a key) then 
popped that direction (by releasing the key); any subsequent directions would immediately be 
designated as the "recently pressed" key. This wouldn't work in a situation where a player might 
hold down one key (say D), press another key, and release (say S), while still holding down the
original key (D). In a situation like this, the D key would be popped from the stack, S would be 
pushed then popped, but since D was never released, it would not be pushed on again as a new keypress, 
therefore stopping the tank from moving. 

To remedy this, we used an ArrayList (after experimenting with HashSets for a bit). Using a fixed 
size ArrayList (4 indexes). We could set each one of the keypresses to one slot in the list. So say
we had the same situation as above; D is pressed and held down, S is pressed and released, D continues 
to be held down. In that situation, D would be the recently pressed key, then S would receive the 
designation. Note that D was not removed from the list like it was in the stack. Now, when S is 
released, S is removed from the list and the mostRecentlyPressed value is reassigned to D. This way of 
recording keypresses is just more fluid and intuitive overall, and so we choose to run with this particular
design decision.

Now, HandleMoveRequest makes use of a passed direction and appoints that direction's key
(left = A key) as the most recently pressed key. Then it adds the direction to the "movements"
ArrayList. 

CancelMoveRequest tracks the release of a directional key and sets the mostRecentlyPressed string
to the direction most recently placed within "movements". If there are no movements left in the list, 
then the method simply clears the ArrayList and the mostRecentlyPressed variable to allow for a fresh reset.

As you can see, the two methods above make efficient use of the passed "movements" ArrayList, making
the decision for its use over a stack beneficial to our program.

HandleMouseMovement and HandleMouseRequest are both designed to update the server on the direction 
of the tank's turret and the firing state of the tank itself. HandleMouseMovement is referenced within
the TankWarsGame.cs code and receives a normalized Vector2D. We chose to serialize the direction of 
the turret using a "Controls" JSON object. Using the JSON, we can update the server as to the client's
view of the tank (firing state, turret direction, movement) and avoid any lost data. HandleMouseRequest
is designed to aid in sending the appropriate JSON by identifying the firing state ("main" or "alt") from
a mouse click and assigning the field appropriately.

CancelMouseRequest is designed as another helper. Making sure that the states of the JSON fields beings sent
in HandleMouseMovement are correct. The method simply takes account of whether or not a tank is firing and 
sets the relevant fields.

JsonField and ProcessMessages are perhaps the most purposefully designed methods within the solution. 
ProcessMessages is built on a foundation from the same method in PS7. However, this version parses 
out the JSON fields within the byte array passed from the socket (using JsonField as a helper). The 
fields are checked within a switch and if a JSON field matches, then the JSON object is rebuilt via 
deserialization. The choice for a switch was made because we wanted to avoid running through multiple 
"if" statements during every frame update. Rather, going through the options in a switch and rebuilding 
allowed for a streamlined deserialization process.

JsonField is designed as a helper to ProcessMessages. In that the method examines a JSON field and 
determines what type of field it is. This field is then returned in a string to the ProcessMessages
method.
--------------------------------

EXTRA FEATURES!
--------------------------------
Ok. So above we have outlined our design decisions and issues. Now time for the interesting bits added
to this version of Tank Wars.

Firstly, the background. Taking innovation from perhaps the greatest game of all time, Tanks! from Wii Play.
We decided to make the background of our game friendly and relaxing to the eye. The wooden floor texture and
log walls within our world provide an experience that not only looks amazing but feels comfortable and fun.

Secondly, the background. Again. Now, while playing our game you may have noticed the far background scrolling
by like the flash games of yore. The "farBackground" as it's designated within the DrawingPanel is meant to give
a sense of scale to the game. Instead of a black border surrounding the world, there is a forest below, in which 
one can see the faraway trees, blurred ever so slightly to grant the illusion of great height. Then there's the 
slight shadow cast by the world itself along the edges. Immersion in gaming requires two things. Fantastic game-
play (which exists in spades here) and attention to detail. The details in the backgrounds, both far and close, are
extra features that ascend the game onto a different level.

Third, explosions and beams. The beams and explosions in this version of Tank Wars are more bombastic and 
eye-catching than those of the demo. 

Fourth, smooth key recognition and transition. As mentioned in Controller Decisions, we implemented an ArrayList 
to record key presses. This allows for the player to press any number of keys they want, in any order, for any 
amount of time, and for the game to process them in the correct sequence. This allows for smooth key combos not 
seen in the demo version.

This game took a lot of time. The art for this game (Camron Wilson) took a lot of time. Adding extra features took
a lot of time as well. But overall, the product shown is worth it. We wish to thank you for reading this text, and 
we thank you for playing our game. Now hop in a server and get back to some Tank Wars.
--------------------------------


++++++++++++++++++++++++++++++++++
PART II: SERVER-SIDE DEVELOPMENT
++++++++++++++++++++++++++++++++++


DESIGN DECISIONS II
-----------------------------
The design of our server utilizes one Project in which there exists a single class. This class being 
ServerController. Though the class is lengthy and contains a nested class, the overall construction
was tailored to favor method grouping and concern management.

To this end, networking methods are grouped with other networking methods. Methods to handle the view
of the server are grouped with methods of the same ilk. The same goes for those methods operating within 
the concerns of model or control as well. There have been many changes to the project and many redesigns 
along the way. However, as it currently stands. The class works efficiently and is easy to maneuver within
the one-class (with a nested class) format.
-----------------------------

MODEL DECISIONS II
------------------------------
Regarding models used for the server, we updated the "World" class within our Models project to contain some
extra variables. These variables allow the server class to access things like engine force, universe size, and the 
speed of projectiles without disturbing the client-side of things. 

The model makes use of a Setup() method. This method is a rework of the FileOpen() method from PS5. Rather than reading
the XML of a spreadsheet, this Setup() allows our server to search for certain tags that relate to the settings of the 
game. In this, we create a workflow for the rest of the connection, by instantiating the settings early on and allowing
them to be accessed by any part of the server connection for any reason. Thus cutting down on any unnecessary callbacks 
to the settings that may slow down server/client communication.

The four methods, HandleNewClients, RecieveName, HandleNewClientRequests, and ProcessMessages are the four methods
that, alongside Setup(), allow for the most manipulation of the model. HandleNewClients establishes a connection 
between server and client while RecieveName informs and updates that client. RecieveName helps the client build
the proper game world and thus allows the client to properly update its models and their properties. This method
also sets the rules of the server's instance of the world into motion.

HandleNewClientRequests simply asks for further data from the client, so the server's world may duplicate
that of the client's and vice versa. Meanwhile, ProcessMessages applies deserialization to the proper models
so that the server's world is consistent with the client's.

These decisions within those methods, alongside Update(), give a lot of freedom regarding the operations
of the server. Instead of fiddling with several parts of one method, these methods allow for one or two
parts of related method to be changed, resulting in server-wide adjustments given a simple revision.
As for the inspiration for these methods, we took that from our PS8 code. Using client code for the networking
aspects and modifying them to better suit the server and also add some changes to the models.
------------------------------

VIEW DECISIONS II
------------------------------
Given that the view of the server is relegated to the server itself, view-concerned code in this project
was designed to update every connected client as to what's happening. In this regard, there are seven 
methods that most heavily impact these view updates: UpdateTankState, SafeMovement, IsIntersectingWithOther, 
RandomLocation, RectangleIntersect, PowerupStaller, and FrameStaller.

Starting with IsIntersectingWithOther. This method is the culmination of hours of code revision. Originally,
to move tanks, we needed a collision detector. This way, walls wouldn't be ignored. However, the initial
code was effective but clunky. Clunky in that the code was lengthy, hard to read, and generally obnoxious.
Another issue with the initial code (and a couple of its evolutions) was that the math for it was not universally
correct. This was an issue that we desperately wanted to solve, given that universally correct code would cut down
dramatically on the amount of unreadable hardcoding that we currently had.

Enter IsIntersectingWithOther. This code allows the server to take two objects, (of predetermined pairs) and 
determine whether they intersect each other. This was/is the universal code that we needed to better
streamline our view-focused methods. By using this, the SafeMovement method was properly developed. SafeMovement 
is a bit that calculates whether a tank is safe to move in a given direction. This method returns a bool that 
is passed to UpdateTankState, the method that moves the tank within the server and sends said movement
to the client (via property changes).

The design for the movement of tanks was shaky at first, but eventually evolved into something better. Our code 
as it currently stands, with the harmony between IsIntersecting, SafeMovement, and UpdateTankState, presents
a very readable and very flexible codebase that can be easily tweaked instead of hardcoding values.

RandomLocation is a method that spawns tanks and powerups at random locations. This method is designed to make
use of the IsIntersectingWithOther method to ensure that objects spawn not only within the world but in spaces
that are not already colliding with walls or other powerups.

RectangleIntersects is a helper to IsIntersectingWithOther. This method acts as the abstract backing to the larger
method's concrete execution. This method is a simple geometry calculus that IsIntersectingWithOther uses on a grander
scale. Again, the decision for such a helper method was made to allow for efficient coding. There is no need to have 
the code of RectangleIntersects repeated 4 times within IsIntersectingWithOther. A helper method is just perfect and 
allows for a less straining read of the program.

PowerupStaller and FrameStaller are both methods that concern the smoothness at which the server's view runs.
Framestaller is built to allow for a proper FPS that matches the settings of the server. PowerupStaller is 
made similarly to FrameStaller but instead makes sure that powerups do not spawn too frequently.
These two stallers allow the view to be uniform across all clients and for the powerups to be in coordination
across multiple clients.

These decisions for the View were made for two main reasons. 
1) Consistency: The view of the server must be in concordance with that of the clients. Thus, we made sure
that at every turn, especially within the movement/firing areas, we made sure that the proper values were
locked and accessed under protection. This, alongside the creation of universal code, allows for multiple
values from multiple clients to be taken in, parsed, and reflected in the server without miscalculation.

2) Maintenance: Many of the methods we wrote regarding the view could have been condensed into one or two
larger methods. Initial drafts had just that. Yet, as we learned and worked past problems regarding
the mathematics and readability of our code; we decided that multiple methods, working on smaller pieces of the
puzzle, resulted in maintainable code. When debugging and testing, any issues regarding the view were easily narrowed
down to one part of one method. Rather than the issue being some bit of math within a wall of calculations.
------------------------------

CONTROLLER DECISIONS II
------------------------------
Controller-related aspects can be found throughout the code, out of necessity. ProcessMessages spawns beams
or projectiles depending on the fire mode passed. Meanwhile, UpdateTankState takes direct controls from a 
client and transforms them into movement. Controller concerns needed to be referenced by other methods at
times to properly translate client actions within the server.

UpdateTankState is the most directly controller-focused method. As mentioned above, the method does make
use of several cousins to achieve its final goal, that being to move the tank. This method works
in conjunction with ProcessMessages. ProcessMessages takes notice of movements and passes them to
UpdateTankeState. It also records firing commands from the client and sends them to two other methods to be carried out.

SpawnProjectile and SpawnBeam are the methods that take the parsed and translated firing mode of a client 
(heavy lifting done by ProcessMessages) and update the firing state of affected tanks. These two methods 
are very similar in what they do, taking the ID of a projectile or beam and updating the server world
as to the existence of these objects.

Then there's the nested Timer class. This class provides two different cooldowns to the controller. Should
a tank fire (main or alt), then the fire-cooldown timer is used. If a tank dies, then the respawn cooldown 
is used. The Timer class gives the server proper delay when considering multiple clients and tanks.
------------------------------

EXTRA FEATURES II!
--------------------------------
We decided to add an extra feature in the form of changing up the powerup ability. Instead of tanks being
powered up and firing an overcharged laser to destroy opponents instantly, they now have been powered up
with extra speedy reloading. This now allows tanks that collect a powerup to turn their slow firing cannon
into a full auto, fast firing machine gun for 4 seconds. These powerups even stack, meaning a tank gets an
additional 4 seconds every time they pick up a powerup.

This gamemode can be set by changing the 'Gamemode' setting in the settings.xml file. This was implemented
simply by checking a GamemodeIsExtra boolean a few times in the code. These include disabling the alt fire
when extra, decreasing the shot cooldown when a tank has a powerup and gamemode is extra, and updating
a tank's state with a new cooldownDuration variable to count down 240 frames (4 seconds).
--------------------------------



++++++++++++++++++++++++++++++++++
	   CONCLUSIONS
++++++++++++++++++++++++++++++++++
------------------------------
Both parts of this project took time to do. The client-side and the server-side, though different in 
function, did share many assets that needed to be swapped and changed on both sides. This was perhaps
the greatest challenge in making the game. We always wanted our code to not only be neat, but practical.
Yet, keeping track of resources and assets, whilst also parsing such things, often led to code that was
messy in its initial state. As time went on, however, we got better and better at taking even the most
simple parts of the program and breaking them down even smaller.

Mathematics and vector-positioning were also two things we had issues with throughout development. Sometimes
staying on one or two issues for an inordinate amount of time before finally solving it with some napkin math.

These challenges, amongst others, presented themselves throughout the game's creation. However, as we
worked more and more, these issues appeared less and less. Though there were times when we fell into the
trap of hardcoding in the later stages, we were much quicker to reverse and redesign in those instances.
Overall, the experience, while challenging, and at times, frustrating, was well worth it.
------------------------------


+----------------------------+
|	  TANK WARS!         |	
+----------------------------+
	    v.3.3.2
		
Wilson and Dauphin. Copyright 2021
in association with,
Kopta Computing Works Ltd.
