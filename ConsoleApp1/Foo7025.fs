namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7025 =
    | Foo of Foo7024
    | Bar

[<RequireQualifiedAccess>]
module Foo7025 =
    let foo: Foo7025 = Foo7025.Foo Foo7024.foo

    let tryGetFoo (foo: Foo7025) : Foo7024 option =
        match foo with
        | Foo7025.Foo foo -> Some foo
        | Foo7025.Bar -> None
