namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6600 =
    | Foo of Foo6599
    | Bar

[<RequireQualifiedAccess>]
module Foo6600 =
    let foo: Foo6600 = Foo6600.Foo Foo6599.foo

    let tryGetFoo (foo: Foo6600) : Foo6599 option =
        match foo with
        | Foo6600.Foo foo -> Some foo
        | Foo6600.Bar -> None
