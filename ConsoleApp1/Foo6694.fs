namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6694 =
    | Foo of Foo6693
    | Bar

[<RequireQualifiedAccess>]
module Foo6694 =
    let foo: Foo6694 = Foo6694.Foo Foo6693.foo

    let tryGetFoo (foo: Foo6694) : Foo6693 option =
        match foo with
        | Foo6694.Foo foo -> Some foo
        | Foo6694.Bar -> None
