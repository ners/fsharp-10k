namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3023 =
    | Foo of Foo3022
    | Bar

[<RequireQualifiedAccess>]
module Foo3023 =
    let foo: Foo3023 = Foo3023.Foo Foo3022.foo

    let tryGetFoo (foo: Foo3023) : Foo3022 option =
        match foo with
        | Foo3023.Foo foo -> Some foo
        | Foo3023.Bar -> None
