namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9481 = Foo of Foo9480 | Bar

[<RequireQualifiedAccess>]
module Foo9481 =
    let foo: Foo9481 = Foo9481.Foo Foo9480.foo
