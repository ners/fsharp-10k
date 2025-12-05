namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2748 =
    | Foo of Foo2747
    | Bar

[<RequireQualifiedAccess>]
module Foo2748 =
    let foo: Foo2748 = Foo2748.Foo Foo2747.foo

    let tryGetFoo (foo: Foo2748) : Foo2747 option =
        match foo with
        | Foo2748.Foo foo -> Some foo
        | Foo2748.Bar -> None
