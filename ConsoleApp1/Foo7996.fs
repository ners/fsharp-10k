namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7996 =
    | Foo of Foo7995
    | Bar

[<RequireQualifiedAccess>]
module Foo7996 =
    let foo: Foo7996 = Foo7996.Foo Foo7995.foo

    let tryGetFoo (foo: Foo7996) : Foo7995 option =
        match foo with
        | Foo7996.Foo foo -> Some foo
        | Foo7996.Bar -> None
