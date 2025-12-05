namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7461 =
    | Foo of Foo7460
    | Bar

[<RequireQualifiedAccess>]
module Foo7461 =
    let foo: Foo7461 = Foo7461.Foo Foo7460.foo

    let tryGetFoo (foo: Foo7461) : Foo7460 option =
        match foo with
        | Foo7461.Foo foo -> Some foo
        | Foo7461.Bar -> None
