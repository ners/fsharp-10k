namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4987 =
    | Foo of Foo4986
    | Bar

[<RequireQualifiedAccess>]
module Foo4987 =
    let foo: Foo4987 = Foo4987.Foo Foo4986.foo

    let tryGetFoo (foo: Foo4987) : Foo4986 option =
        match foo with
        | Foo4987.Foo foo -> Some foo
        | Foo4987.Bar -> None
