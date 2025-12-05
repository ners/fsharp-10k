namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2766 =
    | Foo of Foo2765
    | Bar

[<RequireQualifiedAccess>]
module Foo2766 =
    let foo: Foo2766 = Foo2766.Foo Foo2765.foo

    let tryGetFoo (foo: Foo2766) : Foo2765 option =
        match foo with
        | Foo2766.Foo foo -> Some foo
        | Foo2766.Bar -> None
