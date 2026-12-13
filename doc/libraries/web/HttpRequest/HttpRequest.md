# HttpRequest \(class\)
**Namespace:** `web`

Provides basic HTTP requests functionality\.





## [Constructors](/doc/libraries/web/HttpRequest/funcs/HttpRequest.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.url, this.method, this.headers?, this.body?)`||
|`constructor(this.url)`||
|`constructor(this.url, this.method)`||
|`constructor(this.url, this.method, this.headers?)`||



## Instance Members:
|Name|Summary|
|---------|---------|
|[func wait()](/doc/libraries/web/HttpRequest/funcs/HttpRequest.wait.md)|Sends the request, waits for the result and returns it\.|
|[func send(onComplete?, onError?)](/doc/libraries/web/HttpRequest/funcs/HttpRequest.send.md)|Sends the request asynchronously\.  |
|`var body`|The request body\.|
|`var headers`|The headers for the request\. Must be a `std::Dictionary`\.|
|`var method`|The request method\. Must be a value of the `web::HttpRequestMethod` enum\.|
|`var url`|The url of the request\.|


## Static Members:
_This class does not define public static members._
