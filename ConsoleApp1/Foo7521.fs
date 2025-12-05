namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7521 =
    | Foo of Foo7520
    | Bar

[<RequireQualifiedAccess>]
module Foo7521 =
    let foo: Foo7521 = Foo7521.Foo Foo7520.foo

    let tryGetFoo (foo: Foo7521) : Foo7520 option =
        match foo with
        | Foo7521.Foo foo -> Some foo
        | Foo7521.Bar -> None
