namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9562 = Foo of Foo9561 | Bar

[<RequireQualifiedAccess>]
module Foo9562 =
    let foo: Foo9562 = Foo9562.Foo Foo9561.foo
