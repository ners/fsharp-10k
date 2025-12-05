namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6837 =
    | Foo of Foo6836
    | Bar

[<RequireQualifiedAccess>]
module Foo6837 =
    let foo: Foo6837 = Foo6837.Foo Foo6836.foo

    let tryGetFoo (foo: Foo6837) : Foo6836 option =
        match foo with
        | Foo6837.Foo foo -> Some foo
        | Foo6837.Bar -> None
