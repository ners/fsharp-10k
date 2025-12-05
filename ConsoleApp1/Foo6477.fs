namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6477 =
    | Foo of Foo6476
    | Bar

[<RequireQualifiedAccess>]
module Foo6477 =
    let foo: Foo6477 = Foo6477.Foo Foo6476.foo

    let tryGetFoo (foo: Foo6477) : Foo6476 option =
        match foo with
        | Foo6477.Foo foo -> Some foo
        | Foo6477.Bar -> None
