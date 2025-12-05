namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4367 =
    | Foo of Foo4366
    | Bar

[<RequireQualifiedAccess>]
module Foo4367 =
    let foo: Foo4367 = Foo4367.Foo Foo4366.foo

    let tryGetFoo (foo: Foo4367) : Foo4366 option =
        match foo with
        | Foo4367.Foo foo -> Some foo
        | Foo4367.Bar -> None
