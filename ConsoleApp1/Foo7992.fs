namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7992 =
    | Foo of Foo7991
    | Bar

[<RequireQualifiedAccess>]
module Foo7992 =
    let foo: Foo7992 = Foo7992.Foo Foo7991.foo

    let tryGetFoo (foo: Foo7992) : Foo7991 option =
        match foo with
        | Foo7992.Foo foo -> Some foo
        | Foo7992.Bar -> None
