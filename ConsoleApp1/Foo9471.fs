namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9471 = Foo of Foo9470 | Bar

[<RequireQualifiedAccess>]
module Foo9471 =
    let foo: Foo9471 = Foo9471.Foo Foo9470.foo
