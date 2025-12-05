namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3512 =
    | Foo of Foo3511
    | Bar

[<RequireQualifiedAccess>]
module Foo3512 =
    let foo: Foo3512 = Foo3512.Foo Foo3511.foo

    let tryGetFoo (foo: Foo3512) : Foo3511 option =
        match foo with
        | Foo3512.Foo foo -> Some foo
        | Foo3512.Bar -> None
