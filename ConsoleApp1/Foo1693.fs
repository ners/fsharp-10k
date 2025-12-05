namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1693 =
    | Foo of Foo1692
    | Bar

[<RequireQualifiedAccess>]
module Foo1693 =
    let foo: Foo1693 = Foo1693.Foo Foo1692.foo

    let tryGetFoo (foo: Foo1693) : Foo1692 option =
        match foo with
        | Foo1693.Foo foo -> Some foo
        | Foo1693.Bar -> None
