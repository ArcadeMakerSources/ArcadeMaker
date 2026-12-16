# Exception \(class\)
**Namespace:** `std`

Represents an error message which can be thrown using a `throw` statement\.







## [Constructors](/doc/libraries/std/Exception/funcs/Exception.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.msg)`|Initializes a new exception with a message.|
|`constructor(this.type?, this.msg)`|Initializes a new exception with a type and a message.|
|`constructor(this.type?, this.msg, this.data?)`|Initializes a new exception with a type, a message and additional data.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`const col`|The column in the source in which the error occurred\.|
|`var data`|Additional data attached to the error\.|
|`const line`|The line in the source in which the error occurred\.|
|`var msg`|The error message\.|
|`const source`|The source of the error\.|
|`var type`|The kind of the error\. Usually one of the constants declared in this class\.|


## Static Members:
|Name|Summary|
|---------|---------|
|`const ARGUMENT_NULL`|An argument that cannot be null was null\.|
|`const DIVIDE_BY_ZERO`|An attempt to divide by zero was made\.|
|`const EXTERN_OPERATION_FAILED`|An operation implemented externally failed\.|
|`const INDEX_OUT_OF_RANGE`|An index was outside the valid range\.|
|`const INVALID_ARGUMENT`|An argument had an invalid value\.|
|`const INVALID_OPERATION`|An operation was not valid in the current state\.|
|`const NOT_FOUND`|A requested item was not found\.|
|`const NULL_REFERENCE`|A member was accessed on a null value\.|
|`const STACK_OVERFLOW`|The call stack overflowed\.|
