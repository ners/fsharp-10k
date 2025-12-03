namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2280 = Foo of Foo2279 | Bar

[<RequireQualifiedAccess>]
module Foo2280 =
    let foo: Foo2280 = Foo2280.Foo Foo2279.foo
