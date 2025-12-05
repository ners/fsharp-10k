namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3598 =
    | Foo of Foo3597
    | Bar

[<RequireQualifiedAccess>]
module Foo3598 =
    let foo: Foo3598 = Foo3598.Foo Foo3597.foo

    let tryGetFoo (foo: Foo3598) : Foo3597 option =
        match foo with
        | Foo3598.Foo foo -> Some foo
        | Foo3598.Bar -> None
