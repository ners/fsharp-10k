namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4796 =
    | Foo of Foo4795
    | Bar

[<RequireQualifiedAccess>]
module Foo4796 =
    let foo: Foo4796 = Foo4796.Foo Foo4795.foo

    let tryGetFoo (foo: Foo4796) : Foo4795 option =
        match foo with
        | Foo4796.Foo foo -> Some foo
        | Foo4796.Bar -> None
