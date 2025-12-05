namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7555 =
    | Foo of Foo7554
    | Bar

[<RequireQualifiedAccess>]
module Foo7555 =
    let foo: Foo7555 = Foo7555.Foo Foo7554.foo

    let tryGetFoo (foo: Foo7555) : Foo7554 option =
        match foo with
        | Foo7555.Foo foo -> Some foo
        | Foo7555.Bar -> None
