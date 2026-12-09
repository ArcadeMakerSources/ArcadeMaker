# GameObject \(class\)
**Namespace:** `game`

The model class of game objects in ArcadeMaker \- every game object you create, contains the listed members\.
To initialize a new game object from within code \- use `ArcadeMaker::CreateInstance`\.

## Constructors:
_This class does not define public constructors._


## Instance Members:
|Name|Summary|
|---------|---------|
|outsideRoom\(\)|Determines whether the calling instance is outside the bounds of the active room\.|
|stopPath\(\)|Stops any active path movement for the instance and resets its speed to zero\.|
|deactivate\(\)|Deactivates the calling instance\.|
|activate\(\)|Re\-activates the calling instance, if it was previously deactivated\.|
|drawSelf\(\)||
|destroy\(\)||
|distanceToObject\(object\)|Calculates the distance between the calling game object and the given one\.|
|getAlarm\(index\)|Gets the current value of the specified alarm for the given instance\.|
|pointMeeting\(x, y\)|Tests whether a given point lies within the bounding rectangle of the calling instance\.|
|placeMeeting\(x, y\) \(\+2 overloads\)|Tests whether placing the calling instance at a given position would collide with another instance or type\.|
|instanceMeeting\(x, y\) \(\+2 overloads\)|Returns an instance that would be collided with if the calling instance were placed at the specified point\.|
|placeFree\(x, y\) \(\+1 overloads\)|Determines whether the specified position is free of solid instances for the calling instance\.|
|setAlarm\(index, value\)|Sets the value of the specified alarm for the given instance\.|
|moveTowardsPoint\(x, y, speed\)|Sets the calling instance's direction and speed so it moves towards the specified point\.|
|startPath\(pathID, speed, endAction, absolute\)|Starts the instance following a path resource\.|
|depth||
|direction||
|hspeed||
|imageAlpha||
|imageAngle||
|imageIndex||
|imageSpeed||
|imageXScale||
|imageYScale||
|onPathStepFinished||
|solid||
|speed||
|spriteID||
|vspeed||
|x||
|y||


## Static Members:
|Name|Summary|
|---------|---------|
|all\(\)|Gets all active instances of this object in the room\.|
|first||
|i||
