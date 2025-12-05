namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5627 =
    | Foo of Foo5626
    | Bar

[<RequireQualifiedAccess>]
module Foo5627 =
    let foo: Foo5627 = Foo5627.Foo Foo5626.foo

    let tryGetFoo (foo: Foo5627) : Foo5626 option =
        match foo with
        | Foo5627.Foo foo -> Some foo
        | Foo5627.Bar -> None
