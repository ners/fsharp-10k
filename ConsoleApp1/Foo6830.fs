namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6830 =
    | Foo of Foo6829
    | Bar

[<RequireQualifiedAccess>]
module Foo6830 =
    let foo: Foo6830 = Foo6830.Foo Foo6829.foo

    let tryGetFoo (foo: Foo6830) : Foo6829 option =
        match foo with
        | Foo6830.Foo foo -> Some foo
        | Foo6830.Bar -> None
