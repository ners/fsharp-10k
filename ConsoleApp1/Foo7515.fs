namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7515 =
    | Foo of Foo7514
    | Bar

[<RequireQualifiedAccess>]
module Foo7515 =
    let foo: Foo7515 = Foo7515.Foo Foo7514.foo

    let tryGetFoo (foo: Foo7515) : Foo7514 option =
        match foo with
        | Foo7515.Foo foo -> Some foo
        | Foo7515.Bar -> None
