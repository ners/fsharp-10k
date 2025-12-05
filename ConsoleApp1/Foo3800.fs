namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3800 =
    | Foo of Foo3799
    | Bar

[<RequireQualifiedAccess>]
module Foo3800 =
    let foo: Foo3800 = Foo3800.Foo Foo3799.foo

    let tryGetFoo (foo: Foo3800) : Foo3799 option =
        match foo with
        | Foo3800.Foo foo -> Some foo
        | Foo3800.Bar -> None
