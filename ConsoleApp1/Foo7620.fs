namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7620 =
    | Foo of Foo7619
    | Bar

[<RequireQualifiedAccess>]
module Foo7620 =
    let foo: Foo7620 = Foo7620.Foo Foo7619.foo

    let tryGetFoo (foo: Foo7620) : Foo7619 option =
        match foo with
        | Foo7620.Foo foo -> Some foo
        | Foo7620.Bar -> None
