# ReverseExpr \(class\)
**Namespace:** `linq`

A query expression which reverses the order of the items\.





## Instance Members:
|Name|Summary|
|------|------|
|exec\(\)|Gets the next item in reversed order, or the end sentinel if there are no more items\.
On the first call, all of the items are loaded\.|
|loadBuffer\(\)|Reads all of the items from the previous expression into the buffer\.|
|ReverseExpr\.ctor\(this\.next, this\.end\)|Initializes a new reverse expression\.

|
|buffer||
|end||
|i||
|next||


## Static Members:
|Name|Summary|
|------|------|
