namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7159 =
    | Foo of Foo7158
    | Bar

[<RequireQualifiedAccess>]
module Foo7159 =
    let foo: Foo7159 = Foo7159.Foo Foo7158.foo

    let tryGetFoo (foo: Foo7159) : Foo7158 option =
        match foo with
        | Foo7159.Foo foo -> Some foo
        | Foo7159.Bar -> None
