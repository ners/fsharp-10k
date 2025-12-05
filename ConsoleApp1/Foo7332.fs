namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7332 =
    | Foo of Foo7331
    | Bar

[<RequireQualifiedAccess>]
module Foo7332 =
    let foo: Foo7332 = Foo7332.Foo Foo7331.foo

    let tryGetFoo (foo: Foo7332) : Foo7331 option =
        match foo with
        | Foo7332.Foo foo -> Some foo
        | Foo7332.Bar -> None
