namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1595 =
    | Foo of Foo1594
    | Bar

[<RequireQualifiedAccess>]
module Foo1595 =
    let foo: Foo1595 = Foo1595.Foo Foo1594.foo

    let tryGetFoo (foo: Foo1595) : Foo1594 option =
        match foo with
        | Foo1595.Foo foo -> Some foo
        | Foo1595.Bar -> None
