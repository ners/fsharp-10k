namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7247 =
    | Foo of Foo7246
    | Bar

[<RequireQualifiedAccess>]
module Foo7247 =
    let foo: Foo7247 = Foo7247.Foo Foo7246.foo

    let tryGetFoo (foo: Foo7247) : Foo7246 option =
        match foo with
        | Foo7247.Foo foo -> Some foo
        | Foo7247.Bar -> None
