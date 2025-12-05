namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3664 =
    | Foo of Foo3663
    | Bar

[<RequireQualifiedAccess>]
module Foo3664 =
    let foo: Foo3664 = Foo3664.Foo Foo3663.foo

    let tryGetFoo (foo: Foo3664) : Foo3663 option =
        match foo with
        | Foo3664.Foo foo -> Some foo
        | Foo3664.Bar -> None
