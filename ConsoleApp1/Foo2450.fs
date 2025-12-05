namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2450 =
    | Foo of Foo2449
    | Bar

[<RequireQualifiedAccess>]
module Foo2450 =
    let foo: Foo2450 = Foo2450.Foo Foo2449.foo

    let tryGetFoo (foo: Foo2450) : Foo2449 option =
        match foo with
        | Foo2450.Foo foo -> Some foo
        | Foo2450.Bar -> None
