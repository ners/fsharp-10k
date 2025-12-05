namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6556 =
    | Foo of Foo6555
    | Bar

[<RequireQualifiedAccess>]
module Foo6556 =
    let foo: Foo6556 = Foo6556.Foo Foo6555.foo

    let tryGetFoo (foo: Foo6556) : Foo6555 option =
        match foo with
        | Foo6556.Foo foo -> Some foo
        | Foo6556.Bar -> None
