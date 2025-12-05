namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7733 =
    | Foo of Foo7732
    | Bar

[<RequireQualifiedAccess>]
module Foo7733 =
    let foo: Foo7733 = Foo7733.Foo Foo7732.foo

    let tryGetFoo (foo: Foo7733) : Foo7732 option =
        match foo with
        | Foo7733.Foo foo -> Some foo
        | Foo7733.Bar -> None
