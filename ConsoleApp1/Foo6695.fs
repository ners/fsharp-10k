namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6695 =
    | Foo of Foo6694
    | Bar

[<RequireQualifiedAccess>]
module Foo6695 =
    let foo: Foo6695 = Foo6695.Foo Foo6694.foo

    let tryGetFoo (foo: Foo6695) : Foo6694 option =
        match foo with
        | Foo6695.Foo foo -> Some foo
        | Foo6695.Bar -> None
