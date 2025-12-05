namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1721 =
    | Foo of Foo1720
    | Bar

[<RequireQualifiedAccess>]
module Foo1721 =
    let foo: Foo1721 = Foo1721.Foo Foo1720.foo

    let tryGetFoo (foo: Foo1721) : Foo1720 option =
        match foo with
        | Foo1721.Foo foo -> Some foo
        | Foo1721.Bar -> None
