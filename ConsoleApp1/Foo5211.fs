namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5211 =
    | Foo of Foo5210
    | Bar

[<RequireQualifiedAccess>]
module Foo5211 =
    let foo: Foo5211 = Foo5211.Foo Foo5210.foo

    let tryGetFoo (foo: Foo5211) : Foo5210 option =
        match foo with
        | Foo5211.Foo foo -> Some foo
        | Foo5211.Bar -> None
