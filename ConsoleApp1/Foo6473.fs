namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6473 =
    | Foo of Foo6472
    | Bar

[<RequireQualifiedAccess>]
module Foo6473 =
    let foo: Foo6473 = Foo6473.Foo Foo6472.foo

    let tryGetFoo (foo: Foo6473) : Foo6472 option =
        match foo with
        | Foo6473.Foo foo -> Some foo
        | Foo6473.Bar -> None
