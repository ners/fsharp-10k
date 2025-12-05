namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3695 =
    | Foo of Foo3694
    | Bar

[<RequireQualifiedAccess>]
module Foo3695 =
    let foo: Foo3695 = Foo3695.Foo Foo3694.foo

    let tryGetFoo (foo: Foo3695) : Foo3694 option =
        match foo with
        | Foo3695.Foo foo -> Some foo
        | Foo3695.Bar -> None
