namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3048 =
    | Foo of Foo3047
    | Bar

[<RequireQualifiedAccess>]
module Foo3048 =
    let foo: Foo3048 = Foo3048.Foo Foo3047.foo

    let tryGetFoo (foo: Foo3048) : Foo3047 option =
        match foo with
        | Foo3048.Foo foo -> Some foo
        | Foo3048.Bar -> None
