namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3551 =
    | Foo of Foo3550
    | Bar

[<RequireQualifiedAccess>]
module Foo3551 =
    let foo: Foo3551 = Foo3551.Foo Foo3550.foo

    let tryGetFoo (foo: Foo3551) : Foo3550 option =
        match foo with
        | Foo3551.Foo foo -> Some foo
        | Foo3551.Bar -> None
