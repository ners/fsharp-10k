namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3728 =
    | Foo of Foo3727
    | Bar

[<RequireQualifiedAccess>]
module Foo3728 =
    let foo: Foo3728 = Foo3728.Foo Foo3727.foo

    let tryGetFoo (foo: Foo3728) : Foo3727 option =
        match foo with
        | Foo3728.Foo foo -> Some foo
        | Foo3728.Bar -> None
