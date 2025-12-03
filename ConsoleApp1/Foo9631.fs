namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9631 = Foo of Foo9630 | Bar

[<RequireQualifiedAccess>]
module Foo9631 =
    let foo: Foo9631 = Foo9631.Foo Foo9630.foo
