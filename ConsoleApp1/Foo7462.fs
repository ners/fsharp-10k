namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7462 =
    | Foo of Foo7461
    | Bar

[<RequireQualifiedAccess>]
module Foo7462 =
    let foo: Foo7462 = Foo7462.Foo Foo7461.foo

    let tryGetFoo (foo: Foo7462) : Foo7461 option =
        match foo with
        | Foo7462.Foo foo -> Some foo
        | Foo7462.Bar -> None
