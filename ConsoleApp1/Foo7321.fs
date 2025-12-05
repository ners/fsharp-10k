namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7321 =
    | Foo of Foo7320
    | Bar

[<RequireQualifiedAccess>]
module Foo7321 =
    let foo: Foo7321 = Foo7321.Foo Foo7320.foo

    let tryGetFoo (foo: Foo7321) : Foo7320 option =
        match foo with
        | Foo7321.Foo foo -> Some foo
        | Foo7321.Bar -> None
