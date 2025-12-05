namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7970 =
    | Foo of Foo7969
    | Bar

[<RequireQualifiedAccess>]
module Foo7970 =
    let foo: Foo7970 = Foo7970.Foo Foo7969.foo

    let tryGetFoo (foo: Foo7970) : Foo7969 option =
        match foo with
        | Foo7970.Foo foo -> Some foo
        | Foo7970.Bar -> None
