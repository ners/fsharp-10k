namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2642 =
    | Foo of Foo2641
    | Bar

[<RequireQualifiedAccess>]
module Foo2642 =
    let foo: Foo2642 = Foo2642.Foo Foo2641.foo

    let tryGetFoo (foo: Foo2642) : Foo2641 option =
        match foo with
        | Foo2642.Foo foo -> Some foo
        | Foo2642.Bar -> None
