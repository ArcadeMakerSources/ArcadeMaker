# Date \(class\)
**Namespace:** `std`

Represents a specific date and time\.









## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.year, this.month, this.day, this.hour, this.minute, this.sec, this.millis, this.nanos)|Initializes a new date with all of its fields.|
|constructor(this.year, this.month, this.day, this.hour, this.minute)|Initializes a new date from the given year, month, day, hour and minute. The seconds, milliseconds and nanoseconds are set to 0.|



## Instance Members:
|Name|Summary|
|---------|---------|
|setToNow\(\)|Sets this date to the current date and time\.|
|toString\(\)|Returns a string representation of the date, in the format `day\.month\.year hour:minute`\.|
|toFullString\(\)|Returns a string representation of the date including seconds, milliseconds and nanoseconds\.|
|day|The day of the month\.|
|hour|The hour\.|
|millis|The millisecond\.|
|minute|The minute\.|
|month|The month\.|
|nanos|The nanosecond\.|
|sec|The second\.|
|year|The year\.|


## Static Members:
|Name|Summary|
|---------|---------|
|now\(\)|Gets a new date set to the current date and time\.|
