namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6451 =
    | Foo of Foo6450
    | Bar

[<RequireQualifiedAccess>]
module Foo6451 =
    let foo: Foo6451 = Foo6451.Foo Foo6450.foo

    let tryGetFoo (foo: Foo6451) : Foo6450 option =
        match foo with
        | Foo6451.Foo foo -> Some foo
        | Foo6451.Bar -> None
