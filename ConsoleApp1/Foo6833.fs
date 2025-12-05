namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6833 =
    | Foo of Foo6832
    | Bar

[<RequireQualifiedAccess>]
module Foo6833 =
    let foo: Foo6833 = Foo6833.Foo Foo6832.foo

    let tryGetFoo (foo: Foo6833) : Foo6832 option =
        match foo with
        | Foo6833.Foo foo -> Some foo
        | Foo6833.Bar -> None
