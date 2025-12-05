namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4646 =
    | Foo of Foo4645
    | Bar

[<RequireQualifiedAccess>]
module Foo4646 =
    let foo: Foo4646 = Foo4646.Foo Foo4645.foo

    let tryGetFoo (foo: Foo4646) : Foo4645 option =
        match foo with
        | Foo4646.Foo foo -> Some foo
        | Foo4646.Bar -> None
