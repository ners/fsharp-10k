namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2510 =
    | Foo of Foo2509
    | Bar

[<RequireQualifiedAccess>]
module Foo2510 =
    let foo: Foo2510 = Foo2510.Foo Foo2509.foo

    let tryGetFoo (foo: Foo2510) : Foo2509 option =
        match foo with
        | Foo2510.Foo foo -> Some foo
        | Foo2510.Bar -> None
