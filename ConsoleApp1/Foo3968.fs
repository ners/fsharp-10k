namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3968 =
    | Foo of Foo3967
    | Bar

[<RequireQualifiedAccess>]
module Foo3968 =
    let foo: Foo3968 = Foo3968.Foo Foo3967.foo

    let tryGetFoo (foo: Foo3968) : Foo3967 option =
        match foo with
        | Foo3968.Foo foo -> Some foo
        | Foo3968.Bar -> None
