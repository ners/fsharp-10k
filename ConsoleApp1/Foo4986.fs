namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4986 =
    | Foo of Foo4985
    | Bar

[<RequireQualifiedAccess>]
module Foo4986 =
    let foo: Foo4986 = Foo4986.Foo Foo4985.foo

    let tryGetFoo (foo: Foo4986) : Foo4985 option =
        match foo with
        | Foo4986.Foo foo -> Some foo
        | Foo4986.Bar -> None
