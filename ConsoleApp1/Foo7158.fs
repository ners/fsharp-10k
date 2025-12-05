namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7158 =
    | Foo of Foo7157
    | Bar

[<RequireQualifiedAccess>]
module Foo7158 =
    let foo: Foo7158 = Foo7158.Foo Foo7157.foo

    let tryGetFoo (foo: Foo7158) : Foo7157 option =
        match foo with
        | Foo7158.Foo foo -> Some foo
        | Foo7158.Bar -> None
