namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7327 =
    | Foo of Foo7326
    | Bar

[<RequireQualifiedAccess>]
module Foo7327 =
    let foo: Foo7327 = Foo7327.Foo Foo7326.foo

    let tryGetFoo (foo: Foo7327) : Foo7326 option =
        match foo with
        | Foo7327.Foo foo -> Some foo
        | Foo7327.Bar -> None
