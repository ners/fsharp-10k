namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2464 =
    | Foo of Foo2463
    | Bar

[<RequireQualifiedAccess>]
module Foo2464 =
    let foo: Foo2464 = Foo2464.Foo Foo2463.foo

    let tryGetFoo (foo: Foo2464) : Foo2463 option =
        match foo with
        | Foo2464.Foo foo -> Some foo
        | Foo2464.Bar -> None
