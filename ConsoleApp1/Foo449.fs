namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo449 =
    | Foo of Foo448
    | Bar

[<RequireQualifiedAccess>]
module Foo449 =
    let foo: Foo449 = Foo449.Foo Foo448.foo

    let tryGetFoo (foo: Foo449) : Foo448 option =
        match foo with
        | Foo449.Foo foo -> Some foo
        | Foo449.Bar -> None
