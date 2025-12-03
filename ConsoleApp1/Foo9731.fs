namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9731 = Foo of Foo9730 | Bar

[<RequireQualifiedAccess>]
module Foo9731 =
    let foo: Foo9731 = Foo9731.Foo Foo9730.foo
