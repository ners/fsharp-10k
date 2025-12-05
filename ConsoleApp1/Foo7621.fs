namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7621 =
    | Foo of Foo7620
    | Bar

[<RequireQualifiedAccess>]
module Foo7621 =
    let foo: Foo7621 = Foo7621.Foo Foo7620.foo

    let tryGetFoo (foo: Foo7621) : Foo7620 option =
        match foo with
        | Foo7621.Foo foo -> Some foo
        | Foo7621.Bar -> None
