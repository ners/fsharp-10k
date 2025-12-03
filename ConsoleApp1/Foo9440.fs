namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9440 = Foo of Foo9439 | Bar

[<RequireQualifiedAccess>]
module Foo9440 =
    let foo: Foo9440 = Foo9440.Foo Foo9439.foo
