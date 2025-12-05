namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2885 =
    | Foo of Foo2884
    | Bar

[<RequireQualifiedAccess>]
module Foo2885 =
    let foo: Foo2885 = Foo2885.Foo Foo2884.foo

    let tryGetFoo (foo: Foo2885) : Foo2884 option =
        match foo with
        | Foo2885.Foo foo -> Some foo
        | Foo2885.Bar -> None
