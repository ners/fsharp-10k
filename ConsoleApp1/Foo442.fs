namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo442 =
    | Foo of Foo441
    | Bar

[<RequireQualifiedAccess>]
module Foo442 =
    let foo: Foo442 = Foo442.Foo Foo441.foo

    let tryGetFoo (foo: Foo442) : Foo441 option =
        match foo with
        | Foo442.Foo foo -> Some foo
        | Foo442.Bar -> None
