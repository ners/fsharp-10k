namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6715 =
    | Foo of Foo6714
    | Bar

[<RequireQualifiedAccess>]
module Foo6715 =
    let foo: Foo6715 = Foo6715.Foo Foo6714.foo

    let tryGetFoo (foo: Foo6715) : Foo6714 option =
        match foo with
        | Foo6715.Foo foo -> Some foo
        | Foo6715.Bar -> None
