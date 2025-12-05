namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7742 =
    | Foo of Foo7741
    | Bar

[<RequireQualifiedAccess>]
module Foo7742 =
    let foo: Foo7742 = Foo7742.Foo Foo7741.foo

    let tryGetFoo (foo: Foo7742) : Foo7741 option =
        match foo with
        | Foo7742.Foo foo -> Some foo
        | Foo7742.Bar -> None
