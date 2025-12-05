namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1749 =
    | Foo of Foo1748
    | Bar

[<RequireQualifiedAccess>]
module Foo1749 =
    let foo: Foo1749 = Foo1749.Foo Foo1748.foo

    let tryGetFoo (foo: Foo1749) : Foo1748 option =
        match foo with
        | Foo1749.Foo foo -> Some foo
        | Foo1749.Bar -> None
