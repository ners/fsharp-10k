namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6096 =
    | Foo of Foo6095
    | Bar

[<RequireQualifiedAccess>]
module Foo6096 =
    let foo: Foo6096 = Foo6096.Foo Foo6095.foo

    let tryGetFoo (foo: Foo6096) : Foo6095 option =
        match foo with
        | Foo6096.Foo foo -> Some foo
        | Foo6096.Bar -> None
