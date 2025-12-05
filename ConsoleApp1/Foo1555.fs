namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1555 =
    | Foo of Foo1554
    | Bar

[<RequireQualifiedAccess>]
module Foo1555 =
    let foo: Foo1555 = Foo1555.Foo Foo1554.foo

    let tryGetFoo (foo: Foo1555) : Foo1554 option =
        match foo with
        | Foo1555.Foo foo -> Some foo
        | Foo1555.Bar -> None
