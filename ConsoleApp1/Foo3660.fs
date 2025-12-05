namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3660 =
    | Foo of Foo3659
    | Bar

[<RequireQualifiedAccess>]
module Foo3660 =
    let foo: Foo3660 = Foo3660.Foo Foo3659.foo

    let tryGetFoo (foo: Foo3660) : Foo3659 option =
        match foo with
        | Foo3660.Foo foo -> Some foo
        | Foo3660.Bar -> None
