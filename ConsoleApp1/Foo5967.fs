namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5967 =
    | Foo of Foo5966
    | Bar

[<RequireQualifiedAccess>]
module Foo5967 =
    let foo: Foo5967 = Foo5967.Foo Foo5966.foo

    let tryGetFoo (foo: Foo5967) : Foo5966 option =
        match foo with
        | Foo5967.Foo foo -> Some foo
        | Foo5967.Bar -> None
