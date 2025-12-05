namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6817 =
    | Foo of Foo6816
    | Bar

[<RequireQualifiedAccess>]
module Foo6817 =
    let foo: Foo6817 = Foo6817.Foo Foo6816.foo

    let tryGetFoo (foo: Foo6817) : Foo6816 option =
        match foo with
        | Foo6817.Foo foo -> Some foo
        | Foo6817.Bar -> None
