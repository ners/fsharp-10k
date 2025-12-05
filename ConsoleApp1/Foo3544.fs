namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3544 =
    | Foo of Foo3543
    | Bar

[<RequireQualifiedAccess>]
module Foo3544 =
    let foo: Foo3544 = Foo3544.Foo Foo3543.foo

    let tryGetFoo (foo: Foo3544) : Foo3543 option =
        match foo with
        | Foo3544.Foo foo -> Some foo
        | Foo3544.Bar -> None
