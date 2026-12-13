# Date \(class\)
**Namespace:** `std`

Represents a specific date and time\.









## [Constructors](/doc/libraries/std/Date/funcs/Date.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.year, this.month, this.day, this.hour, this.minute)`|Initializes a new date from the given year, month, day, hour and minute. The seconds, milliseconds and nanoseconds are set to 0.|
|`constructor(this.year, this.month, this.day, this.hour, this.minute, this.sec, this.millis, this.nanos)`|Initializes a new date with all of its fields.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func setToNow()](/doc/libraries/std/Date/funcs/Date.setToNow.md)|Sets this date to the current date and time\.|
|[func toString()](/doc/libraries/std/Date/funcs/Date.toString.md)|Returns a string representation of the date, in the format `day.month.year hour:minute`\.|
|[func toFullString()](/doc/libraries/std/Date/funcs/Date.toFullString.md)|Returns a string representation of the date including seconds, milliseconds and nanoseconds\.|
|`var day`|The day of the month\.|
|`var hour`|The hour\.|
|`var millis`|The millisecond\.|
|`var minute`|The minute\.|
|`var month`|The month\.|
|`var nanos`|The nanosecond\.|
|`var sec`|The second\.|
|`var year`|The year\.|


## Static Members:
|Name|Summary|
|---------|---------|
|[func now()](/doc/libraries/std/Date/funcs/Date.now.md)|Gets a new date set to the current date and time\.|
