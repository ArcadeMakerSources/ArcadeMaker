# deactivateInstancesInRegion \(function\)
**Namespace:** `ArcadeMaker`


### deactivateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|


### deactivateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight, outside\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|
|outside|No|Whether to only deactivate the instances OUTSIDE the given region, instead of the instances inside it|


### deactivateInstancesInRegion\(regionX, regionY, regionWidth, regionHeight, outside, ignoreMasks\)
Deactivates all of the instances in the given region\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|regionX|No|The x of the region rectangle|
|regionY|No|The Y of the region rectangle|
|regionWidth|No|The width of the region rectangle|
|regionHeight|No|The height of the region rectangle|
|outside|No|Whether to only deactivate the instances OUTSIDE the given region, instead of the instances inside it|
|ignoreMasks|No|If true, the collision detection only respects the x/y values of the instances, ignoring visual parameters, causing a better\-performant operation\.|


