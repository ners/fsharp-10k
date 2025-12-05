namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7442 =
    | Foo of Foo7441
    | Bar

[<RequireQualifiedAccess>]
module Foo7442 =
    let foo: Foo7442 = Foo7442.Foo Foo7441.foo

    let tryGetFoo (foo: Foo7442) : Foo7441 option =
        match foo with
        | Foo7442.Foo foo -> Some foo
        | Foo7442.Bar -> None
