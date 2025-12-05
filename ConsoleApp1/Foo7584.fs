namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7584 =
    | Foo of Foo7583
    | Bar

[<RequireQualifiedAccess>]
module Foo7584 =
    let foo: Foo7584 = Foo7584.Foo Foo7583.foo

    let tryGetFoo (foo: Foo7584) : Foo7583 option =
        match foo with
        | Foo7584.Foo foo -> Some foo
        | Foo7584.Bar -> None
