namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7133 =
    | Foo of Foo7132
    | Bar

[<RequireQualifiedAccess>]
module Foo7133 =
    let foo: Foo7133 = Foo7133.Foo Foo7132.foo

    let tryGetFoo (foo: Foo7133) : Foo7132 option =
        match foo with
        | Foo7133.Foo foo -> Some foo
        | Foo7133.Bar -> None
