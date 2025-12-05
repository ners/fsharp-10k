namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3612 =
    | Foo of Foo3611
    | Bar

[<RequireQualifiedAccess>]
module Foo3612 =
    let foo: Foo3612 = Foo3612.Foo Foo3611.foo

    let tryGetFoo (foo: Foo3612) : Foo3611 option =
        match foo with
        | Foo3612.Foo foo -> Some foo
        | Foo3612.Bar -> None
