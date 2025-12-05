namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2787 =
    | Foo of Foo2786
    | Bar

[<RequireQualifiedAccess>]
module Foo2787 =
    let foo: Foo2787 = Foo2787.Foo Foo2786.foo

    let tryGetFoo (foo: Foo2787) : Foo2786 option =
        match foo with
        | Foo2787.Foo foo -> Some foo
        | Foo2787.Bar -> None
