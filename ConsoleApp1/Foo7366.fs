namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7366 =
    | Foo of Foo7365
    | Bar

[<RequireQualifiedAccess>]
module Foo7366 =
    let foo: Foo7366 = Foo7366.Foo Foo7365.foo

    let tryGetFoo (foo: Foo7366) : Foo7365 option =
        match foo with
        | Foo7366.Foo foo -> Some foo
        | Foo7366.Bar -> None
