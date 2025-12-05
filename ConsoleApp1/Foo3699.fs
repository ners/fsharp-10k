namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3699 =
    | Foo of Foo3698
    | Bar

[<RequireQualifiedAccess>]
module Foo3699 =
    let foo: Foo3699 = Foo3699.Foo Foo3698.foo

    let tryGetFoo (foo: Foo3699) : Foo3698 option =
        match foo with
        | Foo3699.Foo foo -> Some foo
        | Foo3699.Bar -> None
