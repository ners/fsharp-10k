namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9550 = Foo of Foo9549 | Bar

[<RequireQualifiedAccess>]
module Foo9550 =
    let foo: Foo9550 = Foo9550.Foo Foo9549.foo
