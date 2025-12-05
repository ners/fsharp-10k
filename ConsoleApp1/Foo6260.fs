namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6260 =
    | Foo of Foo6259
    | Bar

[<RequireQualifiedAccess>]
module Foo6260 =
    let foo: Foo6260 = Foo6260.Foo Foo6259.foo

    let tryGetFoo (foo: Foo6260) : Foo6259 option =
        match foo with
        | Foo6260.Foo foo -> Some foo
        | Foo6260.Bar -> None
