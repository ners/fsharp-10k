namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5158 =
    | Foo of Foo5157
    | Bar

[<RequireQualifiedAccess>]
module Foo5158 =
    let foo: Foo5158 = Foo5158.Foo Foo5157.foo

    let tryGetFoo (foo: Foo5158) : Foo5157 option =
        match foo with
        | Foo5158.Foo foo -> Some foo
        | Foo5158.Bar -> None
