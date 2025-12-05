namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6852 =
    | Foo of Foo6851
    | Bar

[<RequireQualifiedAccess>]
module Foo6852 =
    let foo: Foo6852 = Foo6852.Foo Foo6851.foo

    let tryGetFoo (foo: Foo6852) : Foo6851 option =
        match foo with
        | Foo6852.Foo foo -> Some foo
        | Foo6852.Bar -> None
