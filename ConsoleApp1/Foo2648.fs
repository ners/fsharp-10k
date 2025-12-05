namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2648 =
    | Foo of Foo2647
    | Bar

[<RequireQualifiedAccess>]
module Foo2648 =
    let foo: Foo2648 = Foo2648.Foo Foo2647.foo

    let tryGetFoo (foo: Foo2648) : Foo2647 option =
        match foo with
        | Foo2648.Foo foo -> Some foo
        | Foo2648.Bar -> None
