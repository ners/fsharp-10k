namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7349 =
    | Foo of Foo7348
    | Bar

[<RequireQualifiedAccess>]
module Foo7349 =
    let foo: Foo7349 = Foo7349.Foo Foo7348.foo

    let tryGetFoo (foo: Foo7349) : Foo7348 option =
        match foo with
        | Foo7349.Foo foo -> Some foo
        | Foo7349.Bar -> None
