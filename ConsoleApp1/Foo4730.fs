namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4730 =
    | Foo of Foo4729
    | Bar

[<RequireQualifiedAccess>]
module Foo4730 =
    let foo: Foo4730 = Foo4730.Foo Foo4729.foo

    let tryGetFoo (foo: Foo4730) : Foo4729 option =
        match foo with
        | Foo4730.Foo foo -> Some foo
        | Foo4730.Bar -> None
