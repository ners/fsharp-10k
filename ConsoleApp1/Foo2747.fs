namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2747 =
    | Foo of Foo2746
    | Bar

[<RequireQualifiedAccess>]
module Foo2747 =
    let foo: Foo2747 = Foo2747.Foo Foo2746.foo

    let tryGetFoo (foo: Foo2747) : Foo2746 option =
        match foo with
        | Foo2747.Foo foo -> Some foo
        | Foo2747.Bar -> None
