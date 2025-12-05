namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6989 =
    | Foo of Foo6988
    | Bar

[<RequireQualifiedAccess>]
module Foo6989 =
    let foo: Foo6989 = Foo6989.Foo Foo6988.foo

    let tryGetFoo (foo: Foo6989) : Foo6988 option =
        match foo with
        | Foo6989.Foo foo -> Some foo
        | Foo6989.Bar -> None
