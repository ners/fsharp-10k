namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7106 =
    | Foo of Foo7105
    | Bar

[<RequireQualifiedAccess>]
module Foo7106 =
    let foo: Foo7106 = Foo7106.Foo Foo7105.foo

    let tryGetFoo (foo: Foo7106) : Foo7105 option =
        match foo with
        | Foo7106.Foo foo -> Some foo
        | Foo7106.Bar -> None
