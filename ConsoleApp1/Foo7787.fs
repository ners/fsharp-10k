namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7787 =
    | Foo of Foo7786
    | Bar

[<RequireQualifiedAccess>]
module Foo7787 =
    let foo: Foo7787 = Foo7787.Foo Foo7786.foo

    let tryGetFoo (foo: Foo7787) : Foo7786 option =
        match foo with
        | Foo7787.Foo foo -> Some foo
        | Foo7787.Bar -> None
