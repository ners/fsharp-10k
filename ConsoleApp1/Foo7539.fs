namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7539 =
    | Foo of Foo7538
    | Bar

[<RequireQualifiedAccess>]
module Foo7539 =
    let foo: Foo7539 = Foo7539.Foo Foo7538.foo

    let tryGetFoo (foo: Foo7539) : Foo7538 option =
        match foo with
        | Foo7539.Foo foo -> Some foo
        | Foo7539.Bar -> None
