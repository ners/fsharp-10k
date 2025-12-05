namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3564 =
    | Foo of Foo3563
    | Bar

[<RequireQualifiedAccess>]
module Foo3564 =
    let foo: Foo3564 = Foo3564.Foo Foo3563.foo

    let tryGetFoo (foo: Foo3564) : Foo3563 option =
        match foo with
        | Foo3564.Foo foo -> Some foo
        | Foo3564.Bar -> None
