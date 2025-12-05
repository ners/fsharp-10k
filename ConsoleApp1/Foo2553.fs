namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2553 =
    | Foo of Foo2552
    | Bar

[<RequireQualifiedAccess>]
module Foo2553 =
    let foo: Foo2553 = Foo2553.Foo Foo2552.foo

    let tryGetFoo (foo: Foo2553) : Foo2552 option =
        match foo with
        | Foo2553.Foo foo -> Some foo
        | Foo2553.Bar -> None
