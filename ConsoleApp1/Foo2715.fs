namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2715 =
    | Foo of Foo2714
    | Bar

[<RequireQualifiedAccess>]
module Foo2715 =
    let foo: Foo2715 = Foo2715.Foo Foo2714.foo

    let tryGetFoo (foo: Foo2715) : Foo2714 option =
        match foo with
        | Foo2715.Foo foo -> Some foo
        | Foo2715.Bar -> None
