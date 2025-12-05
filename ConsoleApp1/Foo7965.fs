namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7965 =
    | Foo of Foo7964
    | Bar

[<RequireQualifiedAccess>]
module Foo7965 =
    let foo: Foo7965 = Foo7965.Foo Foo7964.foo

    let tryGetFoo (foo: Foo7965) : Foo7964 option =
        match foo with
        | Foo7965.Foo foo -> Some foo
        | Foo7965.Bar -> None
