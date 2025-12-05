namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5210 =
    | Foo of Foo5209
    | Bar

[<RequireQualifiedAccess>]
module Foo5210 =
    let foo: Foo5210 = Foo5210.Foo Foo5209.foo

    let tryGetFoo (foo: Foo5210) : Foo5209 option =
        match foo with
        | Foo5210.Foo foo -> Some foo
        | Foo5210.Bar -> None
