namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7203 =
    | Foo of Foo7202
    | Bar

[<RequireQualifiedAccess>]
module Foo7203 =
    let foo: Foo7203 = Foo7203.Foo Foo7202.foo

    let tryGetFoo (foo: Foo7203) : Foo7202 option =
        match foo with
        | Foo7203.Foo foo -> Some foo
        | Foo7203.Bar -> None
