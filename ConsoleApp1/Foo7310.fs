namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7310 =
    | Foo of Foo7309
    | Bar

[<RequireQualifiedAccess>]
module Foo7310 =
    let foo: Foo7310 = Foo7310.Foo Foo7309.foo

    let tryGetFoo (foo: Foo7310) : Foo7309 option =
        match foo with
        | Foo7310.Foo foo -> Some foo
        | Foo7310.Bar -> None
