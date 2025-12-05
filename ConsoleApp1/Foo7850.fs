namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7850 =
    | Foo of Foo7849
    | Bar

[<RequireQualifiedAccess>]
module Foo7850 =
    let foo: Foo7850 = Foo7850.Foo Foo7849.foo

    let tryGetFoo (foo: Foo7850) : Foo7849 option =
        match foo with
        | Foo7850.Foo foo -> Some foo
        | Foo7850.Bar -> None
