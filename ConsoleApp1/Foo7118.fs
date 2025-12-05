namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7118 =
    | Foo of Foo7117
    | Bar

[<RequireQualifiedAccess>]
module Foo7118 =
    let foo: Foo7118 = Foo7118.Foo Foo7117.foo

    let tryGetFoo (foo: Foo7118) : Foo7117 option =
        match foo with
        | Foo7118.Foo foo -> Some foo
        | Foo7118.Bar -> None
