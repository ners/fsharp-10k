namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2509 =
    | Foo of Foo2508
    | Bar

[<RequireQualifiedAccess>]
module Foo2509 =
    let foo: Foo2509 = Foo2509.Foo Foo2508.foo

    let tryGetFoo (foo: Foo2509) : Foo2508 option =
        match foo with
        | Foo2509.Foo foo -> Some foo
        | Foo2509.Bar -> None
