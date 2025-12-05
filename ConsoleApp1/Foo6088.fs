namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6088 =
    | Foo of Foo6087
    | Bar

[<RequireQualifiedAccess>]
module Foo6088 =
    let foo: Foo6088 = Foo6088.Foo Foo6087.foo

    let tryGetFoo (foo: Foo6088) : Foo6087 option =
        match foo with
        | Foo6088.Foo foo -> Some foo
        | Foo6088.Bar -> None
