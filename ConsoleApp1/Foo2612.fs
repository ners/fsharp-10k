namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2612 = Foo of Foo2611 | Bar

[<RequireQualifiedAccess>]
module Foo2612 =
    let foo: Foo2612 = Foo2612.Foo Foo2611.foo
