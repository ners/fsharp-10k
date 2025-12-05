namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7668 =
    | Foo of Foo7667
    | Bar

[<RequireQualifiedAccess>]
module Foo7668 =
    let foo: Foo7668 = Foo7668.Foo Foo7667.foo

    let tryGetFoo (foo: Foo7668) : Foo7667 option =
        match foo with
        | Foo7668.Foo foo -> Some foo
        | Foo7668.Bar -> None
