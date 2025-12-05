namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7648 =
    | Foo of Foo7647
    | Bar

[<RequireQualifiedAccess>]
module Foo7648 =
    let foo: Foo7648 = Foo7648.Foo Foo7647.foo

    let tryGetFoo (foo: Foo7648) : Foo7647 option =
        match foo with
        | Foo7648.Foo foo -> Some foo
        | Foo7648.Bar -> None
