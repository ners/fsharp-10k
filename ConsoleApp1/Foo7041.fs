namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7041 =
    | Foo of Foo7040
    | Bar

[<RequireQualifiedAccess>]
module Foo7041 =
    let foo: Foo7041 = Foo7041.Foo Foo7040.foo

    let tryGetFoo (foo: Foo7041) : Foo7040 option =
        match foo with
        | Foo7041.Foo foo -> Some foo
        | Foo7041.Bar -> None
