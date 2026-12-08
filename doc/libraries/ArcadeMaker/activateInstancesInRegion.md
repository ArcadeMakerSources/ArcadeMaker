# activateInstancesInRegion \(function\)
**Namespace:** `ArcadeMaker`


### activateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|


### activateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?, outside?\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|
|outside|Yes|Whether to only activate the instances OUTSIDE the given region, instead of the instances inside it|


### activateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?, outside?, ignoreMasks?\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|
|outside|Yes|Whether to only activate the instances OUTSIDE the given region, instead of the instances inside it|
|ignoreMasks|Yes|If true, the collision detection only respects the x/y values of the instances, ignoring visual parameters, causing a better\-performant operation\.|


