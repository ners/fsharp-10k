namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6931 =
    | Foo of Foo6930
    | Bar

[<RequireQualifiedAccess>]
module Foo6931 =
    let foo: Foo6931 = Foo6931.Foo Foo6930.foo

    let tryGetFoo (foo: Foo6931) : Foo6930 option =
        match foo with
        | Foo6931.Foo foo -> Some foo
        | Foo6931.Bar -> None
