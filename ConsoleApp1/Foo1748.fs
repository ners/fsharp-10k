namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1748 =
    | Foo of Foo1747
    | Bar

[<RequireQualifiedAccess>]
module Foo1748 =
    let foo: Foo1748 = Foo1748.Foo Foo1747.foo

    let tryGetFoo (foo: Foo1748) : Foo1747 option =
        match foo with
        | Foo1748.Foo foo -> Some foo
        | Foo1748.Bar -> None
