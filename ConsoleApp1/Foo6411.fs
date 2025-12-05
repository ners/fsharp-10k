namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6411 =
    | Foo of Foo6410
    | Bar

[<RequireQualifiedAccess>]
module Foo6411 =
    let foo: Foo6411 = Foo6411.Foo Foo6410.foo

    let tryGetFoo (foo: Foo6411) : Foo6410 option =
        match foo with
        | Foo6411.Foo foo -> Some foo
        | Foo6411.Bar -> None
