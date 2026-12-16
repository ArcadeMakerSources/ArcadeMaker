# OrderByExpr Constructor
**Constructor Of:** [linq::OrderByExpr](/doc/libraries/linq/internal/OrderByExpr/OrderByExpr.md)

### constructor\(this\.next, this\.end, this\.d, this\.comparer?\)
Initializes a new order\-by expression\.

**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|this\.next|No|The previous expression in the chain\.|
|this\.end|No|The sentinel value which marks the end of the query\.|
|this\.d|No|A function that returns the value to sort by for an item\.|
|this\.comparer|Yes|A custom comparison function, or null to use the default comparison\.|


