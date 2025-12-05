namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2668 =
    | Foo of Foo2667
    | Bar

[<RequireQualifiedAccess>]
module Foo2668 =
    let foo: Foo2668 = Foo2668.Foo Foo2667.foo

    let tryGetFoo (foo: Foo2668) : Foo2667 option =
        match foo with
        | Foo2668.Foo foo -> Some foo
        | Foo2668.Bar -> None
