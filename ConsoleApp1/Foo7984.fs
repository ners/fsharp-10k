namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7984 =
    | Foo of Foo7983
    | Bar

[<RequireQualifiedAccess>]
module Foo7984 =
    let foo: Foo7984 = Foo7984.Foo Foo7983.foo

    let tryGetFoo (foo: Foo7984) : Foo7983 option =
        match foo with
        | Foo7984.Foo foo -> Some foo
        | Foo7984.Bar -> None
