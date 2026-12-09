# activateInstancesInRegion \(function\)
**Namespace:** `ArcadeMaker`


### activateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|


### activateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight, outside\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|
|outside|No|Whether to only activate the instances OUTSIDE the given region, instead of the instances inside it|


### activateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight, outside, ignoreMasks\)
Re\-activates all of the previously\-deactivated instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|
|outside|No|Whether to only activate the instances OUTSIDE the given region, instead of the instances inside it|
|ignoreMasks|No|If true, the collision detection only respects the x/y values of the instances, ignoring visual parameters, causing a better\-performant operation\.|


