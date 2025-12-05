namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7374 =
    | Foo of Foo7373
    | Bar

[<RequireQualifiedAccess>]
module Foo7374 =
    let foo: Foo7374 = Foo7374.Foo Foo7373.foo

    let tryGetFoo (foo: Foo7374) : Foo7373 option =
        match foo with
        | Foo7374.Foo foo -> Some foo
        | Foo7374.Bar -> None
