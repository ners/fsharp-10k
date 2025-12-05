namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9597 =
    | Foo of Foo9596
    | Bar

[<RequireQualifiedAccess>]
module Foo9597 =
    let foo: Foo9597 = Foo9597.Foo Foo9596.foo

    let tryGetFoo (foo: Foo9597) : Foo9596 option =
        match foo with
        | Foo9597.Foo foo -> Some foo
        | Foo9597.Bar -> None
