namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7147 =
    | Foo of Foo7146
    | Bar

[<RequireQualifiedAccess>]
module Foo7147 =
    let foo: Foo7147 = Foo7147.Foo Foo7146.foo

    let tryGetFoo (foo: Foo7147) : Foo7146 option =
        match foo with
        | Foo7147.Foo foo -> Some foo
        | Foo7147.Bar -> None
