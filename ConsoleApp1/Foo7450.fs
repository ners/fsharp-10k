namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7450 =
    | Foo of Foo7449
    | Bar

[<RequireQualifiedAccess>]
module Foo7450 =
    let foo: Foo7450 = Foo7450.Foo Foo7449.foo

    let tryGetFoo (foo: Foo7450) : Foo7449 option =
        match foo with
        | Foo7450.Foo foo -> Some foo
        | Foo7450.Bar -> None
