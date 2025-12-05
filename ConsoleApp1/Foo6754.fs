namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6754 =
    | Foo of Foo6753
    | Bar

[<RequireQualifiedAccess>]
module Foo6754 =
    let foo: Foo6754 = Foo6754.Foo Foo6753.foo

    let tryGetFoo (foo: Foo6754) : Foo6753 option =
        match foo with
        | Foo6754.Foo foo -> Some foo
        | Foo6754.Bar -> None
