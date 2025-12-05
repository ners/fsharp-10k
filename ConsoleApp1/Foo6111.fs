namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6111 =
    | Foo of Foo6110
    | Bar

[<RequireQualifiedAccess>]
module Foo6111 =
    let foo: Foo6111 = Foo6111.Foo Foo6110.foo

    let tryGetFoo (foo: Foo6111) : Foo6110 option =
        match foo with
        | Foo6111.Foo foo -> Some foo
        | Foo6111.Bar -> None
