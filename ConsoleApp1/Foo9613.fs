namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9613 = Foo of Foo9612 | Bar

[<RequireQualifiedAccess>]
module Foo9613 =
    let foo: Foo9613 = Foo9613.Foo Foo9612.foo
