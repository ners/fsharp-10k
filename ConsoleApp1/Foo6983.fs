namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6983 =
    | Foo of Foo6982
    | Bar

[<RequireQualifiedAccess>]
module Foo6983 =
    let foo: Foo6983 = Foo6983.Foo Foo6982.foo

    let tryGetFoo (foo: Foo6983) : Foo6982 option =
        match foo with
        | Foo6983.Foo foo -> Some foo
        | Foo6983.Bar -> None
