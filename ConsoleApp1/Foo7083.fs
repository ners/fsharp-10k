namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7083 =
    | Foo of Foo7082
    | Bar

[<RequireQualifiedAccess>]
module Foo7083 =
    let foo: Foo7083 = Foo7083.Foo Foo7082.foo

    let tryGetFoo (foo: Foo7083) : Foo7082 option =
        match foo with
        | Foo7083.Foo foo -> Some foo
        | Foo7083.Bar -> None
