namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2791 =
    | Foo of Foo2790
    | Bar

[<RequireQualifiedAccess>]
module Foo2791 =
    let foo: Foo2791 = Foo2791.Foo Foo2790.foo

    let tryGetFoo (foo: Foo2791) : Foo2790 option =
        match foo with
        | Foo2791.Foo foo -> Some foo
        | Foo2791.Bar -> None
