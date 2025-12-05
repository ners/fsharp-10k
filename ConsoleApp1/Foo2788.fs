namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2788 =
    | Foo of Foo2787
    | Bar

[<RequireQualifiedAccess>]
module Foo2788 =
    let foo: Foo2788 = Foo2788.Foo Foo2787.foo

    let tryGetFoo (foo: Foo2788) : Foo2787 option =
        match foo with
        | Foo2788.Foo foo -> Some foo
        | Foo2788.Bar -> None
