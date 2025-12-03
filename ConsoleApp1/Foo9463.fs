namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9463 = Foo of Foo9462 | Bar

[<RequireQualifiedAccess>]
module Foo9463 =
    let foo: Foo9463 = Foo9463.Foo Foo9462.foo
