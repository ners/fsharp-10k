namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5280 = Foo of Foo5279 | Bar

[<RequireQualifiedAccess>]
module Foo5280 =
    let foo: Foo5280 = Foo5280.Foo Foo5279.foo
