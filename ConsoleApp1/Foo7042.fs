namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7042 =
    | Foo of Foo7041
    | Bar

[<RequireQualifiedAccess>]
module Foo7042 =
    let foo: Foo7042 = Foo7042.Foo Foo7041.foo

    let tryGetFoo (foo: Foo7042) : Foo7041 option =
        match foo with
        | Foo7042.Foo foo -> Some foo
        | Foo7042.Bar -> None
