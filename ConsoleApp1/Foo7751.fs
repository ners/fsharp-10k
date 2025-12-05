namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7751 =
    | Foo of Foo7750
    | Bar

[<RequireQualifiedAccess>]
module Foo7751 =
    let foo: Foo7751 = Foo7751.Foo Foo7750.foo

    let tryGetFoo (foo: Foo7751) : Foo7750 option =
        match foo with
        | Foo7751.Foo foo -> Some foo
        | Foo7751.Bar -> None
