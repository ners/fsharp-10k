namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6158 =
    | Foo of Foo6157
    | Bar

[<RequireQualifiedAccess>]
module Foo6158 =
    let foo: Foo6158 = Foo6158.Foo Foo6157.foo

    let tryGetFoo (foo: Foo6158) : Foo6157 option =
        match foo with
        | Foo6158.Foo foo -> Some foo
        | Foo6158.Bar -> None
