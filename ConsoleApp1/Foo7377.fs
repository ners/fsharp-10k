namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7377 =
    | Foo of Foo7376
    | Bar

[<RequireQualifiedAccess>]
module Foo7377 =
    let foo: Foo7377 = Foo7377.Foo Foo7376.foo

    let tryGetFoo (foo: Foo7377) : Foo7376 option =
        match foo with
        | Foo7377.Foo foo -> Some foo
        | Foo7377.Bar -> None
