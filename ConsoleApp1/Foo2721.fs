namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2721 =
    | Foo of Foo2720
    | Bar

[<RequireQualifiedAccess>]
module Foo2721 =
    let foo: Foo2721 = Foo2721.Foo Foo2720.foo

    let tryGetFoo (foo: Foo2721) : Foo2720 option =
        match foo with
        | Foo2721.Foo foo -> Some foo
        | Foo2721.Bar -> None
