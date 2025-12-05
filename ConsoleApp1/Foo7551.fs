namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7551 =
    | Foo of Foo7550
    | Bar

[<RequireQualifiedAccess>]
module Foo7551 =
    let foo: Foo7551 = Foo7551.Foo Foo7550.foo

    let tryGetFoo (foo: Foo7551) : Foo7550 option =
        match foo with
        | Foo7551.Foo foo -> Some foo
        | Foo7551.Bar -> None
