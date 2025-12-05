namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5968 =
    | Foo of Foo5967
    | Bar

[<RequireQualifiedAccess>]
module Foo5968 =
    let foo: Foo5968 = Foo5968.Foo Foo5967.foo

    let tryGetFoo (foo: Foo5968) : Foo5967 option =
        match foo with
        | Foo5968.Foo foo -> Some foo
        | Foo5968.Bar -> None
