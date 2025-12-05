namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3661 =
    | Foo of Foo3660
    | Bar

[<RequireQualifiedAccess>]
module Foo3661 =
    let foo: Foo3661 = Foo3661.Foo Foo3660.foo

    let tryGetFoo (foo: Foo3661) : Foo3660 option =
        match foo with
        | Foo3661.Foo foo -> Some foo
        | Foo3661.Bar -> None
