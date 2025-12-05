namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2543 =
    | Foo of Foo2542
    | Bar

[<RequireQualifiedAccess>]
module Foo2543 =
    let foo: Foo2543 = Foo2543.Foo Foo2542.foo

    let tryGetFoo (foo: Foo2543) : Foo2542 option =
        match foo with
        | Foo2543.Foo foo -> Some foo
        | Foo2543.Bar -> None
