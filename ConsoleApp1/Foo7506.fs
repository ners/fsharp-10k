namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7506 =
    | Foo of Foo7505
    | Bar

[<RequireQualifiedAccess>]
module Foo7506 =
    let foo: Foo7506 = Foo7506.Foo Foo7505.foo

    let tryGetFoo (foo: Foo7506) : Foo7505 option =
        match foo with
        | Foo7506.Foo foo -> Some foo
        | Foo7506.Bar -> None
