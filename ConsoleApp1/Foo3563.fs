namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3563 =
    | Foo of Foo3562
    | Bar

[<RequireQualifiedAccess>]
module Foo3563 =
    let foo: Foo3563 = Foo3563.Foo Foo3562.foo

    let tryGetFoo (foo: Foo3563) : Foo3562 option =
        match foo with
        | Foo3563.Foo foo -> Some foo
        | Foo3563.Bar -> None
