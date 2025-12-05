namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7517 =
    | Foo of Foo7516
    | Bar

[<RequireQualifiedAccess>]
module Foo7517 =
    let foo: Foo7517 = Foo7517.Foo Foo7516.foo

    let tryGetFoo (foo: Foo7517) : Foo7516 option =
        match foo with
        | Foo7517.Foo foo -> Some foo
        | Foo7517.Bar -> None
