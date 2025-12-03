namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9503 = Foo of Foo9502 | Bar

[<RequireQualifiedAccess>]
module Foo9503 =
    let foo: Foo9503 = Foo9503.Foo Foo9502.foo
