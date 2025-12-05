namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6086 =
    | Foo of Foo6085
    | Bar

[<RequireQualifiedAccess>]
module Foo6086 =
    let foo: Foo6086 = Foo6086.Foo Foo6085.foo

    let tryGetFoo (foo: Foo6086) : Foo6085 option =
        match foo with
        | Foo6086.Foo foo -> Some foo
        | Foo6086.Bar -> None
