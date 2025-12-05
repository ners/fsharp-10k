namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6475 =
    | Foo of Foo6474
    | Bar

[<RequireQualifiedAccess>]
module Foo6475 =
    let foo: Foo6475 = Foo6475.Foo Foo6474.foo

    let tryGetFoo (foo: Foo6475) : Foo6474 option =
        match foo with
        | Foo6475.Foo foo -> Some foo
        | Foo6475.Bar -> None
