# deactivateInstancesInRegion \(function\)
**Namespace:** `ArcadeMaker`


### deactivateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|


### deactivateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?, outside?\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|
|outside|Yes|Whether to only deactivate the instances OUTSIDE the given region, instead of the instances inside it|


### deactivateInstancesInRegion\(regionX?, regionY?, regionWidth?, regionHeight?, outside?, ignoreMasks?\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|Yes|The x of the region rectangle|
|regionY|Yes|The Y of the region rectangle|
|regionWidth|Yes|The width of the region rectangle|
|regionHeight|Yes|The height of the region rectangle|
|outside|Yes|Whether to only deactivate the instances OUTSIDE the given region, instead of the instances inside it|
|ignoreMasks|Yes|If true, the collision detection only respects the x/y values of the instances, ignoring visual parameters, causing a better\-performant operation\.|


