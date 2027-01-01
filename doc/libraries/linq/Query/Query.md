# Query \(class\)
**Namespace:** `linq`

Represents a lazily evaluated query over a collection\. Query operators such as `where` and `select` are chained
and executed only when the query is iterated or when a terminal operator \(e\.g\. `toArr()`, `count()`\) is called\.
Usually created using `std::q(col)`\.






## [Constructors](/doc/libraries/linq/Query/funcs/Query.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.col)`|Initializes a new query of the given collection.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func getIterator()](/doc/libraries/linq/Query/funcs/Query.getIterator.md)|Gets an object that can iterate on the results of the query\.|
|[func reverse()](/doc/libraries/linq/Query/funcs/Query.reverse.md)|Reverses the order of the items of the query\.|
|[func shuffle()](/doc/libraries/linq/Query/funcs/Query.shuffle.md)|Randomizes the order of the items of the query\.|
|[func distinct()](/doc/libraries/linq/Query/funcs/Query.distinct.md)|Removes duplicates from the query\.|
|[func toList()](/doc/libraries/linq/Query/funcs/Query.toList.md)|Executes the query and returns the results as a `List`\.|
|[func toArr()](/doc/libraries/linq/Query/funcs/Query.toArr.md)|Executes the query and returns the results as an `Array`\.|
|[func count() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.count.md)|Gets the number of items in the query\.|
|[func any() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.any.md)|Returns whether the query contains any items\.|
|[func first() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.first.md)|Gets the first item of the query\. Throws an `Exception` if the query is empty\.|
|[func firstOrNull() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.firstOrNull.md)|Gets the first item of the query, or null if the query is empty\.|
|[func last() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.last.md)|Gets the last item of the query\. Throws an `Exception` if the query is empty\.|
|[func lastOrNull() (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.lastOrNull.md)|Gets the last item of the query, or null if the query is empty\.|
|[func min()](/doc/libraries/linq/Query/funcs/Query.min.md)|Gets the minimum item of the query\.|
|[func max()](/doc/libraries/linq/Query/funcs/Query.max.md)|Gets the maximum item of the query\.|
|[func sum()](/doc/libraries/linq/Query/funcs/Query.sum.md)|Gets the sum of the items of the query\.|
|[func average()](/doc/libraries/linq/Query/funcs/Query.average.md)|Gets the average of the items of the query\.|
|[func select(d)](/doc/libraries/linq/Query/funcs/Query.select.md)|Projects each item of the query into a new form\. |
|[func selectMany(selector)](/doc/libraries/linq/Query/funcs/Query.selectMany.md)|Projects each element of a sequence to a collection and flattens the resulting sequences into one sequence\. |
|[func where(d)](/doc/libraries/linq/Query/funcs/Query.where.md)|Filters the items of the query by a condition\. |
|[func ofType(type)](/doc/libraries/linq/Query/funcs/Query.ofType.md)|Filters the items of the query, keeping only items of the given type / primitive\. Example 1: `const enemies = q(gameObjects).ofType(<obj_enemy>).toList()`\. Example 2: `const numbers = q(inputs).ofType(Primitive._number).toList()`\. |
|[func intersect(col)](/doc/libraries/linq/Query/funcs/Query.intersect.md)|Keeps only the items that also appear in the given collection\. Each item of the given collection can match only once\. |
|[func prepend(val?)](/doc/libraries/linq/Query/funcs/Query.prepend.md)|Adds a value to the beginning of the sequence\. |
|[func append(val?)](/doc/libraries/linq/Query/funcs/Query.append.md)|Appends a value to the end of the query\. |
|[func concat(range)](/doc/libraries/linq/Query/funcs/Query.concat.md)|Appends a sequence onto the end of the query\. |
|[func orderBy(d) (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.orderBy.md)|Sorts the items of the query in ascending order, using the default comparison\. |
|[func groupBy(keySel)](/doc/libraries/linq/Query/funcs/Query.groupBy.md)|Groups the items of the query by a key\. The query then yields `Group` objects\. |
|[func take(num) (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.take.md)|Returns a specified number of contiguous elements from the start of a sequence\. |
|[func takeWhile(predicate)](/doc/libraries/linq/Query/funcs/Query.takeWhile.md)|Returns the items of the query until a condition fails\. |
|[func skipWhile(predicate)](/doc/libraries/linq/Query/funcs/Query.skipWhile.md)|Returns the items of the query starting at the first item which does not match a condition\. |
|[func except(values)](/doc/libraries/linq/Query/funcs/Query.except.md)|Discludes the values of the given collection from the query\. |
|[func union(col)](/doc/libraries/linq/Query/funcs/Query.union.md)|Produces the set union of two sequences\. |
|[func toDictionary(keySelector) (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.toDictionary.md)|Executes the query and returns a `std::Dictionary` of the results, using the given key selector\. |
|[func contains(val?)](/doc/libraries/linq/Query/funcs/Query.contains.md)|Returns whether the query contains the given value\. |
|[func indexOf(val?)](/doc/libraries/linq/Query/funcs/Query.indexOf.md)|Gets the index of the first occurrence of the given value in the query, or null if it was not found\. |
|[func elementAt(i)](/doc/libraries/linq/Query/funcs/Query.elementAt.md)|Gets the item at the given index\. Throws an `Exception` if the index is out of range\. |
|[func elementAtOrNull(i)](/doc/libraries/linq/Query/funcs/Query.elementAtOrNull.md)|Gets the item at the given index, or null if the index is out of range\. |
|[func sequenceEquals(seq) (+1 overloads)](/doc/libraries/linq/Query/funcs/Query.sequenceEquals.md)|Determines whether the given sequence equals the queried one, using the default comparison\. |
|[func zip(collections, projector)](/doc/libraries/linq/Query/funcs/Query.zip.md)|Merges multiple sequences element\-by\-element into a single sequence of projected values, stopping as soon as the shortest input sequence runs out of elements\. Example: ``` const words   = ["one", "two", "three"] const symbols = ["I", "II", "III"] const formatted = q(words).zip([symbols], func(word, symbol) => word + " : " + symbol) ```  |
|[func join(range, sel1, sel2, resultSel)](/doc/libraries/linq/Query/funcs/Query.join.md)|Correlates the items of the query with the items of another collection, based on matching keys\.    |
|`const col`|The collection being queried\.|


## Static Members:
_This class does not define public static members._
