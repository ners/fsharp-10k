namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9496 = Foo of Foo9495 | Bar

[<RequireQualifiedAccess>]
module Foo9496 =
    let foo: Foo9496 = Foo9496.Foo Foo9495.foo
