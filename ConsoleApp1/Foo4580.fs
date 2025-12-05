namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4580 =
    | Foo of Foo4579
    | Bar

[<RequireQualifiedAccess>]
module Foo4580 =
    let foo: Foo4580 = Foo4580.Foo Foo4579.foo

    let tryGetFoo (foo: Foo4580) : Foo4579 option =
        match foo with
        | Foo4580.Foo foo -> Some foo
        | Foo4580.Bar -> None
