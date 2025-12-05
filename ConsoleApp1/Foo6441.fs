namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6441 =
    | Foo of Foo6440
    | Bar

[<RequireQualifiedAccess>]
module Foo6441 =
    let foo: Foo6441 = Foo6441.Foo Foo6440.foo

    let tryGetFoo (foo: Foo6441) : Foo6440 option =
        match foo with
        | Foo6441.Foo foo -> Some foo
        | Foo6441.Bar -> None
