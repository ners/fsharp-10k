namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1429 =
    | Foo of Foo1428
    | Bar

[<RequireQualifiedAccess>]
module Foo1429 =
    let foo: Foo1429 = Foo1429.Foo Foo1428.foo

    let tryGetFoo (foo: Foo1429) : Foo1428 option =
        match foo with
        | Foo1429.Foo foo -> Some foo
        | Foo1429.Bar -> None
