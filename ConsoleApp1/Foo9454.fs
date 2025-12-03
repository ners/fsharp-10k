namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9454 = Foo of Foo9453 | Bar

[<RequireQualifiedAccess>]
module Foo9454 =
    let foo: Foo9454 = Foo9454.Foo Foo9453.foo
