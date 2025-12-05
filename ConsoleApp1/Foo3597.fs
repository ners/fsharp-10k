namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3597 =
    | Foo of Foo3596
    | Bar

[<RequireQualifiedAccess>]
module Foo3597 =
    let foo: Foo3597 = Foo3597.Foo Foo3596.foo

    let tryGetFoo (foo: Foo3597) : Foo3596 option =
        match foo with
        | Foo3597.Foo foo -> Some foo
        | Foo3597.Bar -> None
