namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7122 =
    | Foo of Foo7121
    | Bar

[<RequireQualifiedAccess>]
module Foo7122 =
    let foo: Foo7122 = Foo7122.Foo Foo7121.foo

    let tryGetFoo (foo: Foo7122) : Foo7121 option =
        match foo with
        | Foo7122.Foo foo -> Some foo
        | Foo7122.Bar -> None
