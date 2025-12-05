namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6764 =
    | Foo of Foo6763
    | Bar

[<RequireQualifiedAccess>]
module Foo6764 =
    let foo: Foo6764 = Foo6764.Foo Foo6763.foo

    let tryGetFoo (foo: Foo6764) : Foo6763 option =
        match foo with
        | Foo6764.Foo foo -> Some foo
        | Foo6764.Bar -> None
