namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6846 =
    | Foo of Foo6845
    | Bar

[<RequireQualifiedAccess>]
module Foo6846 =
    let foo: Foo6846 = Foo6846.Foo Foo6845.foo

    let tryGetFoo (foo: Foo6846) : Foo6845 option =
        match foo with
        | Foo6846.Foo foo -> Some foo
        | Foo6846.Bar -> None
