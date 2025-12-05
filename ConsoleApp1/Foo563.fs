namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo563 =
    | Foo of Foo562
    | Bar

[<RequireQualifiedAccess>]
module Foo563 =
    let foo: Foo563 = Foo563.Foo Foo562.foo

    let tryGetFoo (foo: Foo563) : Foo562 option =
        match foo with
        | Foo563.Foo foo -> Some foo
        | Foo563.Bar -> None
