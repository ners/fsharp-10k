namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7309 =
    | Foo of Foo7308
    | Bar

[<RequireQualifiedAccess>]
module Foo7309 =
    let foo: Foo7309 = Foo7309.Foo Foo7308.foo

    let tryGetFoo (foo: Foo7309) : Foo7308 option =
        match foo with
        | Foo7309.Foo foo -> Some foo
        | Foo7309.Bar -> None
