namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1733 =
    | Foo of Foo1732
    | Bar

[<RequireQualifiedAccess>]
module Foo1733 =
    let foo: Foo1733 = Foo1733.Foo Foo1732.foo

    let tryGetFoo (foo: Foo1733) : Foo1732 option =
        match foo with
        | Foo1733.Foo foo -> Some foo
        | Foo1733.Bar -> None
