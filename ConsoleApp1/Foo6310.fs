namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6310 =
    | Foo of Foo6309
    | Bar

[<RequireQualifiedAccess>]
module Foo6310 =
    let foo: Foo6310 = Foo6310.Foo Foo6309.foo

    let tryGetFoo (foo: Foo6310) : Foo6309 option =
        match foo with
        | Foo6310.Foo foo -> Some foo
        | Foo6310.Bar -> None
