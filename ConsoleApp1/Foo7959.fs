namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7959 =
    | Foo of Foo7958
    | Bar

[<RequireQualifiedAccess>]
module Foo7959 =
    let foo: Foo7959 = Foo7959.Foo Foo7958.foo

    let tryGetFoo (foo: Foo7959) : Foo7958 option =
        match foo with
        | Foo7959.Foo foo -> Some foo
        | Foo7959.Bar -> None
