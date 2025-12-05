namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7635 =
    | Foo of Foo7634
    | Bar

[<RequireQualifiedAccess>]
module Foo7635 =
    let foo: Foo7635 = Foo7635.Foo Foo7634.foo

    let tryGetFoo (foo: Foo7635) : Foo7634 option =
        match foo with
        | Foo7635.Foo foo -> Some foo
        | Foo7635.Bar -> None
