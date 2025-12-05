namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2385 =
    | Foo of Foo2384
    | Bar

[<RequireQualifiedAccess>]
module Foo2385 =
    let foo: Foo2385 = Foo2385.Foo Foo2384.foo

    let tryGetFoo (foo: Foo2385) : Foo2384 option =
        match foo with
        | Foo2385.Foo foo -> Some foo
        | Foo2385.Bar -> None
