# HttpRequest \(class\)
**Namespace:** `web`

Provides basic HTTP requests functionality\.





## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.url, this.method, this.headers?, this.body?)||
|constructor(this.url)||
|constructor(this.url, this.method)||
|constructor(this.url, this.method, this.headers?)||



## Instance Members:
|Name|Summary|
|---------|---------|
|wait\(\)|Sends the request, waits for the result and returns it\.|
|send\(onComplete?, onError?\)|Sends the request asynchronously\.  |
|body|The request body\.|
|headers|The headers for the request\. Must be a `std::Dictionary`\.|
|method|The request method\. Must be a value of the `web::HttpRequestMethod` enum\.|
|url|The url of the request\.|


## Static Members:
_This class does not define public static members._
