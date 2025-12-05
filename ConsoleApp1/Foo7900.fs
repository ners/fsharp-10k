namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7900 =
    | Foo of Foo7899
    | Bar

[<RequireQualifiedAccess>]
module Foo7900 =
    let foo: Foo7900 = Foo7900.Foo Foo7899.foo

    let tryGetFoo (foo: Foo7900) : Foo7899 option =
        match foo with
        | Foo7900.Foo foo -> Some foo
        | Foo7900.Bar -> None
