namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6575 =
    | Foo of Foo6574
    | Bar

[<RequireQualifiedAccess>]
module Foo6575 =
    let foo: Foo6575 = Foo6575.Foo Foo6574.foo

    let tryGetFoo (foo: Foo6575) : Foo6574 option =
        match foo with
        | Foo6575.Foo foo -> Some foo
        | Foo6575.Bar -> None
