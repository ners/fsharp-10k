namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8266 = Foo of Foo8265 | Bar

[<RequireQualifiedAccess>]
module Foo8266 =
    let foo: Foo8266 = Foo8266.Foo Foo8265.foo
