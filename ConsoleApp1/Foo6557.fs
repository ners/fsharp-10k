namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6557 =
    | Foo of Foo6556
    | Bar

[<RequireQualifiedAccess>]
module Foo6557 =
    let foo: Foo6557 = Foo6557.Foo Foo6556.foo

    let tryGetFoo (foo: Foo6557) : Foo6556 option =
        match foo with
        | Foo6557.Foo foo -> Some foo
        | Foo6557.Bar -> None
