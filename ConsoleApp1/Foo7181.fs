namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7181 =
    | Foo of Foo7180
    | Bar

[<RequireQualifiedAccess>]
module Foo7181 =
    let foo: Foo7181 = Foo7181.Foo Foo7180.foo

    let tryGetFoo (foo: Foo7181) : Foo7180 option =
        match foo with
        | Foo7181.Foo foo -> Some foo
        | Foo7181.Bar -> None
