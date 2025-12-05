namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7745 =
    | Foo of Foo7744
    | Bar

[<RequireQualifiedAccess>]
module Foo7745 =
    let foo: Foo7745 = Foo7745.Foo Foo7744.foo

    let tryGetFoo (foo: Foo7745) : Foo7744 option =
        match foo with
        | Foo7745.Foo foo -> Some foo
        | Foo7745.Bar -> None
