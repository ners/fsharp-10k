namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1775 =
    | Foo of Foo1774
    | Bar

[<RequireQualifiedAccess>]
module Foo1775 =
    let foo: Foo1775 = Foo1775.Foo Foo1774.foo

    let tryGetFoo (foo: Foo1775) : Foo1774 option =
        match foo with
        | Foo1775.Foo foo -> Some foo
        | Foo1775.Bar -> None
