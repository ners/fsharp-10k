namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2519 = Foo of Foo2518 | Bar

[<RequireQualifiedAccess>]
module Foo2519 =
    let foo: Foo2519 = Foo2519.Foo Foo2518.foo
