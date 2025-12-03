namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9508 = Foo of Foo9507 | Bar

[<RequireQualifiedAccess>]
module Foo9508 =
    let foo: Foo9508 = Foo9508.Foo Foo9507.foo
