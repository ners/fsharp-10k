namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9497 =
    | Foo of Foo9496
    | Bar

[<RequireQualifiedAccess>]
module Foo9497 =
    let foo: Foo9497 = Foo9497.Foo Foo9496.foo

    let tryGetFoo (foo: Foo9497) : Foo9496 option =
        match foo with
        | Foo9497.Foo foo -> Some foo
        | Foo9497.Bar -> None
