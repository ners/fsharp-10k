namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6214 =
    | Foo of Foo6213
    | Bar

[<RequireQualifiedAccess>]
module Foo6214 =
    let foo: Foo6214 = Foo6214.Foo Foo6213.foo

    let tryGetFoo (foo: Foo6214) : Foo6213 option =
        match foo with
        | Foo6214.Foo foo -> Some foo
        | Foo6214.Bar -> None
