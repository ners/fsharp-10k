namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7123 =
    | Foo of Foo7122
    | Bar

[<RequireQualifiedAccess>]
module Foo7123 =
    let foo: Foo7123 = Foo7123.Foo Foo7122.foo

    let tryGetFoo (foo: Foo7123) : Foo7122 option =
        match foo with
        | Foo7123.Foo foo -> Some foo
        | Foo7123.Bar -> None
