namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6494 =
    | Foo of Foo6493
    | Bar

[<RequireQualifiedAccess>]
module Foo6494 =
    let foo: Foo6494 = Foo6494.Foo Foo6493.foo

    let tryGetFoo (foo: Foo6494) : Foo6493 option =
        match foo with
        | Foo6494.Foo foo -> Some foo
        | Foo6494.Bar -> None
