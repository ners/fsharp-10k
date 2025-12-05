namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2644 =
    | Foo of Foo2643
    | Bar

[<RequireQualifiedAccess>]
module Foo2644 =
    let foo: Foo2644 = Foo2644.Foo Foo2643.foo

    let tryGetFoo (foo: Foo2644) : Foo2643 option =
        match foo with
        | Foo2644.Foo foo -> Some foo
        | Foo2644.Bar -> None
