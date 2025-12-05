namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9442 =
    | Foo of Foo9441
    | Bar

[<RequireQualifiedAccess>]
module Foo9442 =
    let foo: Foo9442 = Foo9442.Foo Foo9441.foo

    let tryGetFoo (foo: Foo9442) : Foo9441 option =
        match foo with
        | Foo9442.Foo foo -> Some foo
        | Foo9442.Bar -> None
