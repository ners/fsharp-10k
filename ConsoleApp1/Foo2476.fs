namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2476 =
    | Foo of Foo2475
    | Bar

[<RequireQualifiedAccess>]
module Foo2476 =
    let foo: Foo2476 = Foo2476.Foo Foo2475.foo

    let tryGetFoo (foo: Foo2476) : Foo2475 option =
        match foo with
        | Foo2476.Foo foo -> Some foo
        | Foo2476.Bar -> None
