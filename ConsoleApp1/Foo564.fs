namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo564 =
    | Foo of Foo563
    | Bar

[<RequireQualifiedAccess>]
module Foo564 =
    let foo: Foo564 = Foo564.Foo Foo563.foo

    let tryGetFoo (foo: Foo564) : Foo563 option =
        match foo with
        | Foo564.Foo foo -> Some foo
        | Foo564.Bar -> None
