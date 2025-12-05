namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7094 =
    | Foo of Foo7093
    | Bar

[<RequireQualifiedAccess>]
module Foo7094 =
    let foo: Foo7094 = Foo7094.Foo Foo7093.foo

    let tryGetFoo (foo: Foo7094) : Foo7093 option =
        match foo with
        | Foo7094.Foo foo -> Some foo
        | Foo7094.Bar -> None
