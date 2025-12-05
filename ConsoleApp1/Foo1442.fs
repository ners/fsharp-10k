namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1442 =
    | Foo of Foo1441
    | Bar

[<RequireQualifiedAccess>]
module Foo1442 =
    let foo: Foo1442 = Foo1442.Foo Foo1441.foo

    let tryGetFoo (foo: Foo1442) : Foo1441 option =
        match foo with
        | Foo1442.Foo foo -> Some foo
        | Foo1442.Bar -> None
