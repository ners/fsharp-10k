namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9473 = Foo of Foo9472 | Bar

[<RequireQualifiedAccess>]
module Foo9473 =
    let foo: Foo9473 = Foo9473.Foo Foo9472.foo
