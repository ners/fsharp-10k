namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9319 = Foo of Foo9318 | Bar

[<RequireQualifiedAccess>]
module Foo9319 =
    let foo: Foo9319 = Foo9319.Foo Foo9318.foo
