# JoinExpr Constructor
**Constructor Of:** [linq::JoinExpr](/doc/libraries/linq/internal/JoinExpr/JoinExpr.md)

### constructor\(this\.next, this\.end, this\.range2, this\.selector1, this\.selector2, this\.resultSel\)
Initializes a new join expression\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|this\.next|No|The previous expression in the chain\.|
|this\.end|No|The sentinel value which marks the end of the query\.|
|this\.range2|No|The collection to join with\.|
|this\.selector1|No|A function that returns the key of an item of the query\.|
|this\.selector2|No|A function that returns the key of an item of the joined collection\.|
|this\.resultSel|No|A function that returns the result for a matching pair of items\.|


