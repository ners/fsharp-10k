namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7328 =
    | Foo of Foo7327
    | Bar

[<RequireQualifiedAccess>]
module Foo7328 =
    let foo: Foo7328 = Foo7328.Foo Foo7327.foo

    let tryGetFoo (foo: Foo7328) : Foo7327 option =
        match foo with
        | Foo7328.Foo foo -> Some foo
        | Foo7328.Bar -> None
