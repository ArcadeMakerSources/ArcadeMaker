# Exception \(class\)
**Namespace:** `std`

Represents an error message which can be thrown using a `throw` statement\.







## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.type?, this.msg)|Initializes a new exception with a type and a message.|
|constructor(this.msg)|Initializes a new exception with a message.|
|constructor(this.type?, this.msg, this.data?)|Initializes a new exception with a type, a message and additional data.|



## Instance Members:
|Name|Summary|
|---------|---------|
|col|The column in the source in which the error occurred\.|
|data|Additional data attached to the error\.|
|line|The line in the source in which the error occurred\.|
|msg|The error message\.|
|source|The source of the error\.|
|type|The kind of the error\. Usually one of the constants declared in this class\.|


## Static Members:
|Name|Summary|
|---------|---------|
|ARGUMENT\_NULL|An argument that cannot be null was null\.|
|DIVIDE\_BY\_ZERO|An attempt to divide by zero was made\.|
|EXTERN\_OPERATION\_FAILED|An operation implemented externally \(by the host\) failed\.|
|INDEX\_OUT\_OF\_RANGE|An index was outside the valid range\.|
|INVALID\_ARGUMENT|An argument had an invalid value\.|
|INVALID\_OPERATION|An operation was not valid in the current state\.|
|NOT\_FOUND|A requested item was not found\.|
|NULL\_REFERENCE|A member was accessed on a null value\.|
|STACK\_OVERFLOW|The call stack overflowed\.|
