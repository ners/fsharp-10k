namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7251 =
    | Foo of Foo7250
    | Bar

[<RequireQualifiedAccess>]
module Foo7251 =
    let foo: Foo7251 = Foo7251.Foo Foo7250.foo

    let tryGetFoo (foo: Foo7251) : Foo7250 option =
        match foo with
        | Foo7251.Foo foo -> Some foo
        | Foo7251.Bar -> None
