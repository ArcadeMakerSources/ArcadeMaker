# StaticRequirements \(class\)
**Namespace:** `std`

Defines whether a static or non\-static member is required\.

## Constructors:
|Signature|Summary|
|---------|---------|
|constructor()|(Default constructor).|



## Instance Members:
_This class does not define public instance members._


## Static Members:
|Name|Summary|
|---------|---------|
|[func getValueName(value)](/doc/libraries/std/StaticRequirements/funcs/StaticRequirements.getValueName.md)|Gets the name of the given enum value\. You can set a different name using the `std::DisplayName` attribute\.|
|`const doNotRequire`|There is no requirement regarding the member being static\.|
|`const requireNonStatic`|The member must be non\-static\.|
|`const requireStatic`|The member must be static\.|
