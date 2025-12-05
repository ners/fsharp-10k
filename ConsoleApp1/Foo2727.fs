namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2727 =
    | Foo of Foo2726
    | Bar

[<RequireQualifiedAccess>]
module Foo2727 =
    let foo: Foo2727 = Foo2727.Foo Foo2726.foo

    let tryGetFoo (foo: Foo2727) : Foo2726 option =
        match foo with
        | Foo2727.Foo foo -> Some foo
        | Foo2727.Bar -> None
