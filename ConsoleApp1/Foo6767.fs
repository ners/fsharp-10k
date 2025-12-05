namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6767 =
    | Foo of Foo6766
    | Bar

[<RequireQualifiedAccess>]
module Foo6767 =
    let foo: Foo6767 = Foo6767.Foo Foo6766.foo

    let tryGetFoo (foo: Foo6767) : Foo6766 option =
        match foo with
        | Foo6767.Foo foo -> Some foo
        | Foo6767.Bar -> None
