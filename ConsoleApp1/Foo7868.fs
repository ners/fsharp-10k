namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7868 =
    | Foo of Foo7867
    | Bar

[<RequireQualifiedAccess>]
module Foo7868 =
    let foo: Foo7868 = Foo7868.Foo Foo7867.foo

    let tryGetFoo (foo: Foo7868) : Foo7867 option =
        match foo with
        | Foo7868.Foo foo -> Some foo
        | Foo7868.Bar -> None
