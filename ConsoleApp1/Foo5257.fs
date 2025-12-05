namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5257 =
    | Foo of Foo5256
    | Bar

[<RequireQualifiedAccess>]
module Foo5257 =
    let foo: Foo5257 = Foo5257.Foo Foo5256.foo

    let tryGetFoo (foo: Foo5257) : Foo5256 option =
        match foo with
        | Foo5257.Foo foo -> Some foo
        | Foo5257.Bar -> None
