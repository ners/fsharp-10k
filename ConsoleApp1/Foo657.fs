namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo657 =
    | Foo of Foo656
    | Bar

[<RequireQualifiedAccess>]
module Foo657 =
    let foo: Foo657 = Foo657.Foo Foo656.foo

    let tryGetFoo (foo: Foo657) : Foo656 option =
        match foo with
        | Foo657.Foo foo -> Some foo
        | Foo657.Bar -> None
