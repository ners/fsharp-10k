namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2442 =
    | Foo of Foo2441
    | Bar

[<RequireQualifiedAccess>]
module Foo2442 =
    let foo: Foo2442 = Foo2442.Foo Foo2441.foo

    let tryGetFoo (foo: Foo2442) : Foo2441 option =
        match foo with
        | Foo2442.Foo foo -> Some foo
        | Foo2442.Bar -> None
