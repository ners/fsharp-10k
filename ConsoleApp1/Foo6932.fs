namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6932 =
    | Foo of Foo6931
    | Bar

[<RequireQualifiedAccess>]
module Foo6932 =
    let foo: Foo6932 = Foo6932.Foo Foo6931.foo

    let tryGetFoo (foo: Foo6932) : Foo6931 option =
        match foo with
        | Foo6932.Foo foo -> Some foo
        | Foo6932.Bar -> None
