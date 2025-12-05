namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6597 =
    | Foo of Foo6596
    | Bar

[<RequireQualifiedAccess>]
module Foo6597 =
    let foo: Foo6597 = Foo6597.Foo Foo6596.foo

    let tryGetFoo (foo: Foo6597) : Foo6596 option =
        match foo with
        | Foo6597.Foo foo -> Some foo
        | Foo6597.Bar -> None
