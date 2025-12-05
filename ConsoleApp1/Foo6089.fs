namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6089 =
    | Foo of Foo6088
    | Bar

[<RequireQualifiedAccess>]
module Foo6089 =
    let foo: Foo6089 = Foo6089.Foo Foo6088.foo

    let tryGetFoo (foo: Foo6089) : Foo6088 option =
        match foo with
        | Foo6089.Foo foo -> Some foo
        | Foo6089.Bar -> None
