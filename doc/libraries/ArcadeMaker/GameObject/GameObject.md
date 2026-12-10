# GameObject \(class\)
**Namespace:** `game`

The model class of game objects in ArcadeMaker \- every game object you create, contains the listed members\.
To initialize a new game object from within code \- use `ArcadeMaker::CreateInstance`\.

## Constructors:
_This class does not define public constructors._


## Instance Members:
|Name|Summary|
|---------|---------|
|`func outsideRoom()`|Determines whether the calling instance is outside the bounds of the active room\.|
|`func stopPath()`|Stops any active path movement for the instance and resets its speed to zero\.|
|`func deactivate()`|Deactivates the calling instance\.|
|`func activate()`|Re\-activates the calling instance, if it was previously deactivated\.|
|`func drawSelf()`|Draws an instance of a game object\.|
|`func destroy()`|Destroys an instance of a game object\.|
|`func distanceToObject(object)`|Calculates the distance between the calling game object and the given one\.|
|`func getAlarm(index)`|Gets the current value of the specified alarm for the given instance\.|
|`func pointMeeting(x, y)`|Tests whether a given point lies within the bounding rectangle of the calling instance\.|
|`func placeMeeting(x, y) (+2 overloads)`|Tests whether placing the calling instance at a given position would collide with another instance or type\.|
|`func instanceMeeting(x, y) (+2 overloads)`|Returns an instance that would be collided with if the calling instance were placed at the specified point\.|
|`func placeFree(x, y) (+1 overloads)`|Determines whether the specified position is free of solid instances for the calling instance\.|
|`func setAlarm(index, value)`|Sets the value of the specified alarm for the given instance\.|
|`func moveTowardsPoint(x, y, speed)`|Sets the calling instance's direction and speed so it moves towards the specified point\.|
|`func startPath(pathID, speed, endAction, absolute)`|Starts the instance following a path resource\.|
|`var depth`||
|`var direction`||
|`var hspeed`||
|`var imageAlpha`||
|`var imageAngle`||
|`var imageIndex`||
|`var imageSpeed`||
|`var imageXScale`||
|`var imageYScale`||
|`var onPathStepFinished`||
|`var solid`||
|`var speed`||
|`var spriteID`||
|`var vspeed`||
|`var x`||
|`var y`||


## Static Members:
|Name|Summary|
|---------|---------|
|`func all()`|Gets all active instances of this object in the room\.|
|`const first`||
|`const i`||
