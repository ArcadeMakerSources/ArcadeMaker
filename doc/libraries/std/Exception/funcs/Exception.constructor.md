# Exception Constructor
**Constructor Of:** [std::Exception](/doc/libraries/std/Exception/Exception.md)

### constructor\(this\.msg\)
Initializes a new exception with a message\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|this\.msg|No|The error message\.|


### constructor\(this\.type?, this\.msg\)
Initializes a new exception with a type and a message\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|this\.type|Yes|The kind of the error\. Usually one of the constants declared in this class\.|
|this\.msg|No|The error message\.|


### constructor\(this\.type?, this\.msg, this\.data?\)
Initializes a new exception with a type, a message and additional data\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|this\.type|Yes|The kind of the error\. Usually one of the constants declared in this class\.|
|this\.msg|No|The error message\.|
|this\.data|Yes|Additional data attached to the error\.|


