namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5696 =
    | Foo of Foo5695
    | Bar

[<RequireQualifiedAccess>]
module Foo5696 =
    let foo: Foo5696 = Foo5696.Foo Foo5695.foo

    let tryGetFoo (foo: Foo5696) : Foo5695 option =
        match foo with
        | Foo5696.Foo foo -> Some foo
        | Foo5696.Bar -> None
