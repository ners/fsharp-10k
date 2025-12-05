namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7582 =
    | Foo of Foo7581
    | Bar

[<RequireQualifiedAccess>]
module Foo7582 =
    let foo: Foo7582 = Foo7582.Foo Foo7581.foo

    let tryGetFoo (foo: Foo7582) : Foo7581 option =
        match foo with
        | Foo7582.Foo foo -> Some foo
        | Foo7582.Bar -> None
