namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6412 =
    | Foo of Foo6411
    | Bar

[<RequireQualifiedAccess>]
module Foo6412 =
    let foo: Foo6412 = Foo6412.Foo Foo6411.foo

    let tryGetFoo (foo: Foo6412) : Foo6411 option =
        match foo with
        | Foo6412.Foo foo -> Some foo
        | Foo6412.Bar -> None
