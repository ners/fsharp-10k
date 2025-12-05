namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6978 =
    | Foo of Foo6977
    | Bar

[<RequireQualifiedAccess>]
module Foo6978 =
    let foo: Foo6978 = Foo6978.Foo Foo6977.foo

    let tryGetFoo (foo: Foo6978) : Foo6977 option =
        match foo with
        | Foo6978.Foo foo -> Some foo
        | Foo6978.Bar -> None
