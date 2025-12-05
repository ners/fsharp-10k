namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7338 =
    | Foo of Foo7337
    | Bar

[<RequireQualifiedAccess>]
module Foo7338 =
    let foo: Foo7338 = Foo7338.Foo Foo7337.foo

    let tryGetFoo (foo: Foo7338) : Foo7337 option =
        match foo with
        | Foo7338.Foo foo -> Some foo
        | Foo7338.Bar -> None
