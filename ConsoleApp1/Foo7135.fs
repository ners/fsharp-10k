namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7135 =
    | Foo of Foo7134
    | Bar

[<RequireQualifiedAccess>]
module Foo7135 =
    let foo: Foo7135 = Foo7135.Foo Foo7134.foo

    let tryGetFoo (foo: Foo7135) : Foo7134 option =
        match foo with
        | Foo7135.Foo foo -> Some foo
        | Foo7135.Bar -> None
