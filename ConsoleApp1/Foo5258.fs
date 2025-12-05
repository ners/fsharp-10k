namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5258 =
    | Foo of Foo5257
    | Bar

[<RequireQualifiedAccess>]
module Foo5258 =
    let foo: Foo5258 = Foo5258.Foo Foo5257.foo

    let tryGetFoo (foo: Foo5258) : Foo5257 option =
        match foo with
        | Foo5258.Foo foo -> Some foo
        | Foo5258.Bar -> None
