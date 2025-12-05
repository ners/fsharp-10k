namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6730 =
    | Foo of Foo6729
    | Bar

[<RequireQualifiedAccess>]
module Foo6730 =
    let foo: Foo6730 = Foo6730.Foo Foo6729.foo

    let tryGetFoo (foo: Foo6730) : Foo6729 option =
        match foo with
        | Foo6730.Foo foo -> Some foo
        | Foo6730.Bar -> None
