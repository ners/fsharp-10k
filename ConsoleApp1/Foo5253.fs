namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5253 =
    | Foo of Foo5252
    | Bar

[<RequireQualifiedAccess>]
module Foo5253 =
    let foo: Foo5253 = Foo5253.Foo Foo5252.foo

    let tryGetFoo (foo: Foo5253) : Foo5252 option =
        match foo with
        | Foo5253.Foo foo -> Some foo
        | Foo5253.Bar -> None
