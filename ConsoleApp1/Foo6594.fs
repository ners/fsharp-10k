namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6594 =
    | Foo of Foo6593
    | Bar

[<RequireQualifiedAccess>]
module Foo6594 =
    let foo: Foo6594 = Foo6594.Foo Foo6593.foo

    let tryGetFoo (foo: Foo6594) : Foo6593 option =
        match foo with
        | Foo6594.Foo foo -> Some foo
        | Foo6594.Bar -> None
