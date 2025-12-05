namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6022 =
    | Foo of Foo6021
    | Bar

[<RequireQualifiedAccess>]
module Foo6022 =
    let foo: Foo6022 = Foo6022.Foo Foo6021.foo

    let tryGetFoo (foo: Foo6022) : Foo6021 option =
        match foo with
        | Foo6022.Foo foo -> Some foo
        | Foo6022.Bar -> None
