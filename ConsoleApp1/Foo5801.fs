namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5801 =
    | Foo of Foo5800
    | Bar

[<RequireQualifiedAccess>]
module Foo5801 =
    let foo: Foo5801 = Foo5801.Foo Foo5800.foo

    let tryGetFoo (foo: Foo5801) : Foo5800 option =
        match foo with
        | Foo5801.Foo foo -> Some foo
        | Foo5801.Bar -> None
