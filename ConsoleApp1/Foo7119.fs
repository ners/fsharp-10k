namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7119 =
    | Foo of Foo7118
    | Bar

[<RequireQualifiedAccess>]
module Foo7119 =
    let foo: Foo7119 = Foo7119.Foo Foo7118.foo

    let tryGetFoo (foo: Foo7119) : Foo7118 option =
        match foo with
        | Foo7119.Foo foo -> Some foo
        | Foo7119.Bar -> None
