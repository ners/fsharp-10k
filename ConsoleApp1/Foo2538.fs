namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2538 =
    | Foo of Foo2537
    | Bar

[<RequireQualifiedAccess>]
module Foo2538 =
    let foo: Foo2538 = Foo2538.Foo Foo2537.foo

    let tryGetFoo (foo: Foo2538) : Foo2537 option =
        match foo with
        | Foo2538.Foo foo -> Some foo
        | Foo2538.Bar -> None
