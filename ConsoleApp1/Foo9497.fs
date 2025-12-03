namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9497 = Foo of Foo9496 | Bar

[<RequireQualifiedAccess>]
module Foo9497 =
    let foo: Foo9497 = Foo9497.Foo Foo9496.foo
