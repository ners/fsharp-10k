namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7834 =
    | Foo of Foo7833
    | Bar

[<RequireQualifiedAccess>]
module Foo7834 =
    let foo: Foo7834 = Foo7834.Foo Foo7833.foo

    let tryGetFoo (foo: Foo7834) : Foo7833 option =
        match foo with
        | Foo7834.Foo foo -> Some foo
        | Foo7834.Bar -> None
