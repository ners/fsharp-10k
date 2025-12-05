namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6021 =
    | Foo of Foo6020
    | Bar

[<RequireQualifiedAccess>]
module Foo6021 =
    let foo: Foo6021 = Foo6021.Foo Foo6020.foo

    let tryGetFoo (foo: Foo6021) : Foo6020 option =
        match foo with
        | Foo6021.Foo foo -> Some foo
        | Foo6021.Bar -> None
