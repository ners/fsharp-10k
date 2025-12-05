namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2675 =
    | Foo of Foo2674
    | Bar

[<RequireQualifiedAccess>]
module Foo2675 =
    let foo: Foo2675 = Foo2675.Foo Foo2674.foo

    let tryGetFoo (foo: Foo2675) : Foo2674 option =
        match foo with
        | Foo2675.Foo foo -> Some foo
        | Foo2675.Bar -> None
