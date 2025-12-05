namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3486 =
    | Foo of Foo3485
    | Bar

[<RequireQualifiedAccess>]
module Foo3486 =
    let foo: Foo3486 = Foo3486.Foo Foo3485.foo

    let tryGetFoo (foo: Foo3486) : Foo3485 option =
        match foo with
        | Foo3486.Foo foo -> Some foo
        | Foo3486.Bar -> None
