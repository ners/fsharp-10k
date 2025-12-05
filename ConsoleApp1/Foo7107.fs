namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7107 =
    | Foo of Foo7106
    | Bar

[<RequireQualifiedAccess>]
module Foo7107 =
    let foo: Foo7107 = Foo7107.Foo Foo7106.foo

    let tryGetFoo (foo: Foo7107) : Foo7106 option =
        match foo with
        | Foo7107.Foo foo -> Some foo
        | Foo7107.Bar -> None
