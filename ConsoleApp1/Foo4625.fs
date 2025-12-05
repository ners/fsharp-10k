namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4625 =
    | Foo of Foo4624
    | Bar

[<RequireQualifiedAccess>]
module Foo4625 =
    let foo: Foo4625 = Foo4625.Foo Foo4624.foo

    let tryGetFoo (foo: Foo4625) : Foo4624 option =
        match foo with
        | Foo4625.Foo foo -> Some foo
        | Foo4625.Bar -> None
