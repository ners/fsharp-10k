namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6650 =
    | Foo of Foo6649
    | Bar

[<RequireQualifiedAccess>]
module Foo6650 =
    let foo: Foo6650 = Foo6650.Foo Foo6649.foo

    let tryGetFoo (foo: Foo6650) : Foo6649 option =
        match foo with
        | Foo6650.Foo foo -> Some foo
        | Foo6650.Bar -> None
