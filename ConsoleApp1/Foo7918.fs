namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7918 =
    | Foo of Foo7917
    | Bar

[<RequireQualifiedAccess>]
module Foo7918 =
    let foo: Foo7918 = Foo7918.Foo Foo7917.foo

    let tryGetFoo (foo: Foo7918) : Foo7917 option =
        match foo with
        | Foo7918.Foo foo -> Some foo
        | Foo7918.Bar -> None
