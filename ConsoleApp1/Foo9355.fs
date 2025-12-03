namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9355 = Foo of Foo9354 | Bar

[<RequireQualifiedAccess>]
module Foo9355 =
    let foo: Foo9355 = Foo9355.Foo Foo9354.foo
