namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1742 =
    | Foo of Foo1741
    | Bar

[<RequireQualifiedAccess>]
module Foo1742 =
    let foo: Foo1742 = Foo1742.Foo Foo1741.foo

    let tryGetFoo (foo: Foo1742) : Foo1741 option =
        match foo with
        | Foo1742.Foo foo -> Some foo
        | Foo1742.Bar -> None
