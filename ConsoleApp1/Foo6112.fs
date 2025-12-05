namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6112 =
    | Foo of Foo6111
    | Bar

[<RequireQualifiedAccess>]
module Foo6112 =
    let foo: Foo6112 = Foo6112.Foo Foo6111.foo

    let tryGetFoo (foo: Foo6112) : Foo6111 option =
        match foo with
        | Foo6112.Foo foo -> Some foo
        | Foo6112.Bar -> None
