namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7465 =
    | Foo of Foo7464
    | Bar

[<RequireQualifiedAccess>]
module Foo7465 =
    let foo: Foo7465 = Foo7465.Foo Foo7464.foo

    let tryGetFoo (foo: Foo7465) : Foo7464 option =
        match foo with
        | Foo7465.Foo foo -> Some foo
        | Foo7465.Bar -> None
