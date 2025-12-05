namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6053 =
    | Foo of Foo6052
    | Bar

[<RequireQualifiedAccess>]
module Foo6053 =
    let foo: Foo6053 = Foo6053.Foo Foo6052.foo

    let tryGetFoo (foo: Foo6053) : Foo6052 option =
        match foo with
        | Foo6053.Foo foo -> Some foo
        | Foo6053.Bar -> None
