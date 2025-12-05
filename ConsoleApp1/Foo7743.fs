namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7743 =
    | Foo of Foo7742
    | Bar

[<RequireQualifiedAccess>]
module Foo7743 =
    let foo: Foo7743 = Foo7743.Foo Foo7742.foo

    let tryGetFoo (foo: Foo7743) : Foo7742 option =
        match foo with
        | Foo7743.Foo foo -> Some foo
        | Foo7743.Bar -> None
