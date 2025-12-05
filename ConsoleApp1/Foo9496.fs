namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9496 =
    | Foo of Foo9495
    | Bar

[<RequireQualifiedAccess>]
module Foo9496 =
    let foo: Foo9496 = Foo9496.Foo Foo9495.foo

    let tryGetFoo (foo: Foo9496) : Foo9495 option =
        match foo with
        | Foo9496.Foo foo -> Some foo
        | Foo9496.Bar -> None
