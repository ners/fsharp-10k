namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7581 =
    | Foo of Foo7580
    | Bar

[<RequireQualifiedAccess>]
module Foo7581 =
    let foo: Foo7581 = Foo7581.Foo Foo7580.foo

    let tryGetFoo (foo: Foo7581) : Foo7580 option =
        match foo with
        | Foo7581.Foo foo -> Some foo
        | Foo7581.Bar -> None
