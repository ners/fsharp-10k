namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9439 = Foo of Foo9438 | Bar

[<RequireQualifiedAccess>]
module Foo9439 =
    let foo: Foo9439 = Foo9439.Foo Foo9438.foo
