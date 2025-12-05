namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7537 =
    | Foo of Foo7536
    | Bar

[<RequireQualifiedAccess>]
module Foo7537 =
    let foo: Foo7537 = Foo7537.Foo Foo7536.foo

    let tryGetFoo (foo: Foo7537) : Foo7536 option =
        match foo with
        | Foo7537.Foo foo -> Some foo
        | Foo7537.Bar -> None
