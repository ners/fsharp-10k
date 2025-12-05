namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6755 =
    | Foo of Foo6754
    | Bar

[<RequireQualifiedAccess>]
module Foo6755 =
    let foo: Foo6755 = Foo6755.Foo Foo6754.foo

    let tryGetFoo (foo: Foo6755) : Foo6754 option =
        match foo with
        | Foo6755.Foo foo -> Some foo
        | Foo6755.Bar -> None
