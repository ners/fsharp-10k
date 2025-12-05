namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2557 =
    | Foo of Foo2556
    | Bar

[<RequireQualifiedAccess>]
module Foo2557 =
    let foo: Foo2557 = Foo2557.Foo Foo2556.foo

    let tryGetFoo (foo: Foo2557) : Foo2556 option =
        match foo with
        | Foo2557.Foo foo -> Some foo
        | Foo2557.Bar -> None
