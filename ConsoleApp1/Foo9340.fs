namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9340 = Foo of Foo9339 | Bar

[<RequireQualifiedAccess>]
module Foo9340 =
    let foo: Foo9340 = Foo9340.Foo Foo9339.foo
