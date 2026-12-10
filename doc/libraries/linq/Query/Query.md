# Query \(class\)
**Namespace:** `linq`

Represents a lazily evaluated query over a collection\. Query operators such as `where` and `select` are chained
and executed only when the query is iterated or when a terminal operator \(e\.g\. `toArr()`, `count()`\) is called\.
Usually created using `std::q(col)`\.






## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.col)`|Initializes a new query of the given collection.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func reset()`|Restarts the iteration of the source collection\.|
|`func getIterator()`|Gets an object that can iterate on the results of the query\.|
|`func exec()`|Gets the next item of the source collection, or the end sentinel if there are no more items\.|
|`func reverse()`|Reverses the order of the items of the query\.|
|`func shuffle()`|Randomizes the order of the items of the query\.|
|`func toList()`|Executes the query and returns the results as a `List`\.|
|`func toArr()`|Executes the query and returns the results as an `Array`\.|
|`func count() (+1 overloads)`|Gets the number of items in the query\.|
|`func any() (+1 overloads)`|Returns whether the query contains any items\.|
|`func first() (+1 overloads)`|Gets the first item of the query\. Throws an `Exception` if the query is empty\.|
|`func firstOrNull() (+1 overloads)`|Gets the first item of the query, or null if the query is empty\.|
|`func last() (+1 overloads)`|Gets the last item of the query\. Throws an `Exception` if the query is empty\.|
|`func lastOrNull() (+1 overloads)`|Gets the last item of the query, or null if the query is empty\.|
|`func min()`|Gets the minimum item of the query\.|
|`func max()`|Gets the maximum item of the query\.|
|`func sum()`|Gets the sum of the items of the query\.|
|`func average()`|Gets the average of the items of the query\.|
|`func addExpr(e)`|Adds an expression to the end of the query chain\. |
|`func select(d)`|Projects each item of the query into a new form\. |
|`func where(d)`|Filters the items of the query by a condition\. |
|`func ofType(type)`|Filters the items of the query, keeping only items of the given type / primitive\. |
|`func intersect(col)`|Keeps only the items that also appear in the given collection\. Each item of the given collection can match only once\. |
|`func append(val?)`|Appends a value to the end of the query\. |
|`func appendRange(range)`|Appends a collection of values to the end of the query\. |
|`func orderBy(d) (+1 overloads)`|Sorts the items of the query in ascending order, using the default comparison\. |
|`func groupBy(keySel)`|Groups the items of the query by a key\. The query then yields `Group` objects\. |
|`func contains(val?)`|Returns whether the query contains the given value\. |
|`func indexOf(val?)`|Gets the index of the first occurrence of the given value in the query, or null if it was not found\. |
|`func elementAt(i)`|Gets the item at the given index\. Throws an `Exception` if the index is out of range\. |
|`func elementAtOrNull(i)`|Gets the item at the given index, or null if the index is out of range\. |
|`func join(range, sel1, sel2, resultSel)`|Correlates the items of the query with the items of another collection, based on matching keys\.    |
|`var col`|The collection being queried\.|
|`var end`|A sentinel value returned by expressions when there are no more items\.|
|`var expr`|The list of query expressions added so far\.|
|`var it`|The iterator of the source collection, used during execution\.|
|`var lastExpr`|The last expression in the chain, which is executed to get the next item of the query\.|


## Static Members:
_This class does not define public static members._
