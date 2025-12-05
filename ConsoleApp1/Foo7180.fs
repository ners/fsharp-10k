namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7180 =
    | Foo of Foo7179
    | Bar

[<RequireQualifiedAccess>]
module Foo7180 =
    let foo: Foo7180 = Foo7180.Foo Foo7179.foo

    let tryGetFoo (foo: Foo7180) : Foo7179 option =
        match foo with
        | Foo7180.Foo foo -> Some foo
        | Foo7180.Bar -> None
