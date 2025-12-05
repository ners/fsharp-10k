namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6680 =
    | Foo of Foo6679
    | Bar

[<RequireQualifiedAccess>]
module Foo6680 =
    let foo: Foo6680 = Foo6680.Foo Foo6679.foo

    let tryGetFoo (foo: Foo6680) : Foo6679 option =
        match foo with
        | Foo6680.Foo foo -> Some foo
        | Foo6680.Bar -> None
