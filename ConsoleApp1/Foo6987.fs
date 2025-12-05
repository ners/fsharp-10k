namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6987 =
    | Foo of Foo6986
    | Bar

[<RequireQualifiedAccess>]
module Foo6987 =
    let foo: Foo6987 = Foo6987.Foo Foo6986.foo

    let tryGetFoo (foo: Foo6987) : Foo6986 option =
        match foo with
        | Foo6987.Foo foo -> Some foo
        | Foo6987.Bar -> None
