namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5396 = Foo of Foo5395 | Bar

[<RequireQualifiedAccess>]
module Foo5396 =
    let foo: Foo5396 = Foo5396.Foo Foo5395.foo
