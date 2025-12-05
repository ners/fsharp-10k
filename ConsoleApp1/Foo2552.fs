namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2552 =
    | Foo of Foo2551
    | Bar

[<RequireQualifiedAccess>]
module Foo2552 =
    let foo: Foo2552 = Foo2552.Foo Foo2551.foo

    let tryGetFoo (foo: Foo2552) : Foo2551 option =
        match foo with
        | Foo2552.Foo foo -> Some foo
        | Foo2552.Bar -> None
