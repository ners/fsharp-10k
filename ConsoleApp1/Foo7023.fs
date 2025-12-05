namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7023 =
    | Foo of Foo7022
    | Bar

[<RequireQualifiedAccess>]
module Foo7023 =
    let foo: Foo7023 = Foo7023.Foo Foo7022.foo

    let tryGetFoo (foo: Foo7023) : Foo7022 option =
        match foo with
        | Foo7023.Foo foo -> Some foo
        | Foo7023.Bar -> None
