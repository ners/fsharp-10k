namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6968 =
    | Foo of Foo6967
    | Bar

[<RequireQualifiedAccess>]
module Foo6968 =
    let foo: Foo6968 = Foo6968.Foo Foo6967.foo

    let tryGetFoo (foo: Foo6968) : Foo6967 option =
        match foo with
        | Foo6968.Foo foo -> Some foo
        | Foo6968.Bar -> None
