TANK WARS README
Wilson and Dauphin. Copyright 2021

Authors: Camron Wilson & Walker Dauphin
Fall Semester 2021
CS 3500


+----------------------------+
|	  TANK WARS!         |	
+----------------------------+
	    v.3.2

INDEX:
-----------------------------

++++++++++++++++++++++++++++++++++
PART I: CLIENT SIDE DEVELOPMENT
++++++++++++++++++++++++++++++++++
DESIGN DECISIONS OVERVIEW: Line 36
MODEL DECISIONS: Line 53
VIEW DECISIONs: Line 86
CONTROLLER DECISIONs: Line 114
EXTRA FEATURES: Line 204 ***VERY EXCITING AND INNOVATIVE STUFF, READ FIRST***

++++++++++++++++++++++++++++++++++
PART II: SERVER SIDE DEVELOPMENT: 
++++++++++++++++++++++++++++++++++
DESIGN DECISIONS OVERVIEW PT II:
MODEL DECISIONS: Line 40
VIEW DECISIONs: Line 73
CONTROLLER DECISIONs: Line 101
EXTRA FEATURES: Line 191 ***VERY EXCITING AND INNOVATIVE STUFF, READ FIRST***
-----------------------------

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


PART II: SERVER SIDE DEVELOPMENT
--------------------------------


MODEL DECISIONS
------------------------------
Regarding models used within the server, we updated the "World" class within our Models project to contain some
extra variables. These variables allow the server class to access things like engine force, universe size, and the 
speed of projectiles without disturbing the client-side of things. 

Within the server are two dictionaries and a single HashSet. The set contains the walls within the server while the 
dictionaries contain the tanks and connected clients respectively. This design allows for the server to be in essence,
self-sufficient. The client and tank dictionaries allow for ease of access and change when the server updates certain 
facets of data. Also, by changing data structures exclusive to the server, we run no risk of accidentally contaminating
the same data structures on the client-side.

The model makes use of a Setup() method. This method is a rework of the FileOpen() method from PS5. Rather than reading
the XML of a spreadsheet, this Setup() allows our server to search for certain tags that relate to the settings of the 
game. In this, we create a workflow for the rest of the connection, by instantiating the settings early on and allowing
them to be accessed by any part of the server connection for any reason. Thus cutting down on any unnecessary callbacks 
to the settings that may slow down server/client communication.

+----------------------------+
|	  TANK WARS!         |	
+----------------------------+
	    v.3.2
		
Wilson and Dauphin. Copyright 2021
in association with,
Kopta Computing Works Ltd.
