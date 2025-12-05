namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7375 =
    | Foo of Foo7374
    | Bar

[<RequireQualifiedAccess>]
module Foo7375 =
    let foo: Foo7375 = Foo7375.Foo Foo7374.foo

    let tryGetFoo (foo: Foo7375) : Foo7374 option =
        match foo with
        | Foo7375.Foo foo -> Some foo
        | Foo7375.Bar -> None
