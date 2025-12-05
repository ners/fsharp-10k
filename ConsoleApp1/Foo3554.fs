namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3554 =
    | Foo of Foo3553
    | Bar

[<RequireQualifiedAccess>]
module Foo3554 =
    let foo: Foo3554 = Foo3554.Foo Foo3553.foo

    let tryGetFoo (foo: Foo3554) : Foo3553 option =
        match foo with
        | Foo3554.Foo foo -> Some foo
        | Foo3554.Bar -> None
