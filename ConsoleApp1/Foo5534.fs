namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5534 = Foo of Foo5533 | Bar

[<RequireQualifiedAccess>]
module Foo5534 =
    let foo: Foo5534 = Foo5534.Foo Foo5533.foo
