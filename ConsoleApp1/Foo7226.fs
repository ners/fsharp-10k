namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7226 =
    | Foo of Foo7225
    | Bar

[<RequireQualifiedAccess>]
module Foo7226 =
    let foo: Foo7226 = Foo7226.Foo Foo7225.foo

    let tryGetFoo (foo: Foo7226) : Foo7225 option =
        match foo with
        | Foo7226.Foo foo -> Some foo
        | Foo7226.Bar -> None
