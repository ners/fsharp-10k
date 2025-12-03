namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9612 = Foo of Foo9611 | Bar

[<RequireQualifiedAccess>]
module Foo9612 =
    let foo: Foo9612 = Foo9612.Foo Foo9611.foo
