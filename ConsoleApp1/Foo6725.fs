namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6725 =
    | Foo of Foo6724
    | Bar

[<RequireQualifiedAccess>]
module Foo6725 =
    let foo: Foo6725 = Foo6725.Foo Foo6724.foo

    let tryGetFoo (foo: Foo6725) : Foo6724 option =
        match foo with
        | Foo6725.Foo foo -> Some foo
        | Foo6725.Bar -> None
