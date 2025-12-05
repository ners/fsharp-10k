namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7385 =
    | Foo of Foo7384
    | Bar

[<RequireQualifiedAccess>]
module Foo7385 =
    let foo: Foo7385 = Foo7385.Foo Foo7384.foo

    let tryGetFoo (foo: Foo7385) : Foo7384 option =
        match foo with
        | Foo7385.Foo foo -> Some foo
        | Foo7385.Bar -> None
