namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7826 =
    | Foo of Foo7825
    | Bar

[<RequireQualifiedAccess>]
module Foo7826 =
    let foo: Foo7826 = Foo7826.Foo Foo7825.foo

    let tryGetFoo (foo: Foo7826) : Foo7825 option =
        match foo with
        | Foo7826.Foo foo -> Some foo
        | Foo7826.Bar -> None
