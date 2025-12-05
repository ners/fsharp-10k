namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6988 =
    | Foo of Foo6987
    | Bar

[<RequireQualifiedAccess>]
module Foo6988 =
    let foo: Foo6988 = Foo6988.Foo Foo6987.foo

    let tryGetFoo (foo: Foo6988) : Foo6987 option =
        match foo with
        | Foo6988.Foo foo -> Some foo
        | Foo6988.Bar -> None
