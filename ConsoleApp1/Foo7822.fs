namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7822 =
    | Foo of Foo7821
    | Bar

[<RequireQualifiedAccess>]
module Foo7822 =
    let foo: Foo7822 = Foo7822.Foo Foo7821.foo

    let tryGetFoo (foo: Foo7822) : Foo7821 option =
        match foo with
        | Foo7822.Foo foo -> Some foo
        | Foo7822.Bar -> None
