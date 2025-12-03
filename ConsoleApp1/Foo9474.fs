namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9474 = Foo of Foo9473 | Bar

[<RequireQualifiedAccess>]
module Foo9474 =
    let foo: Foo9474 = Foo9474.Foo Foo9473.foo
