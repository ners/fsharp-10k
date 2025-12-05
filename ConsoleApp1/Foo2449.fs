namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2449 =
    | Foo of Foo2448
    | Bar

[<RequireQualifiedAccess>]
module Foo2449 =
    let foo: Foo2449 = Foo2449.Foo Foo2448.foo

    let tryGetFoo (foo: Foo2449) : Foo2448 option =
        match foo with
        | Foo2449.Foo foo -> Some foo
        | Foo2449.Bar -> None
