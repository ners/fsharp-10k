namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7248 =
    | Foo of Foo7247
    | Bar

[<RequireQualifiedAccess>]
module Foo7248 =
    let foo: Foo7248 = Foo7248.Foo Foo7247.foo

    let tryGetFoo (foo: Foo7248) : Foo7247 option =
        match foo with
        | Foo7248.Foo foo -> Some foo
        | Foo7248.Bar -> None
