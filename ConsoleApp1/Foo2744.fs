namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2744 =
    | Foo of Foo2743
    | Bar

[<RequireQualifiedAccess>]
module Foo2744 =
    let foo: Foo2744 = Foo2744.Foo Foo2743.foo

    let tryGetFoo (foo: Foo2744) : Foo2743 option =
        match foo with
        | Foo2744.Foo foo -> Some foo
        | Foo2744.Bar -> None
