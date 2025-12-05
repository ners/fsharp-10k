namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1443 =
    | Foo of Foo1442
    | Bar

[<RequireQualifiedAccess>]
module Foo1443 =
    let foo: Foo1443 = Foo1443.Foo Foo1442.foo

    let tryGetFoo (foo: Foo1443) : Foo1442 option =
        match foo with
        | Foo1443.Foo foo -> Some foo
        | Foo1443.Bar -> None
