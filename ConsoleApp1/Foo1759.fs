namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1759 =
    | Foo of Foo1758
    | Bar

[<RequireQualifiedAccess>]
module Foo1759 =
    let foo: Foo1759 = Foo1759.Foo Foo1758.foo

    let tryGetFoo (foo: Foo1759) : Foo1758 option =
        match foo with
        | Foo1759.Foo foo -> Some foo
        | Foo1759.Bar -> None
