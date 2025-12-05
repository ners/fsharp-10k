namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3022 =
    | Foo of Foo3021
    | Bar

[<RequireQualifiedAccess>]
module Foo3022 =
    let foo: Foo3022 = Foo3022.Foo Foo3021.foo

    let tryGetFoo (foo: Foo3022) : Foo3021 option =
        match foo with
        | Foo3022.Foo foo -> Some foo
        | Foo3022.Bar -> None
