namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7670 =
    | Foo of Foo7669
    | Bar

[<RequireQualifiedAccess>]
module Foo7670 =
    let foo: Foo7670 = Foo7670.Foo Foo7669.foo

    let tryGetFoo (foo: Foo7670) : Foo7669 option =
        match foo with
        | Foo7670.Foo foo -> Some foo
        | Foo7670.Bar -> None
