namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9341 = Foo of Foo9340 | Bar

[<RequireQualifiedAccess>]
module Foo9341 =
    let foo: Foo9341 = Foo9341.Foo Foo9340.foo
