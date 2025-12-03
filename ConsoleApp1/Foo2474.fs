namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2474 = Foo of Foo2473 | Bar

[<RequireQualifiedAccess>]
module Foo2474 =
    let foo: Foo2474 = Foo2474.Foo Foo2473.foo
