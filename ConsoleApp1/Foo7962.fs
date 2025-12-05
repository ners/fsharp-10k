namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7962 =
    | Foo of Foo7961
    | Bar

[<RequireQualifiedAccess>]
module Foo7962 =
    let foo: Foo7962 = Foo7962.Foo Foo7961.foo

    let tryGetFoo (foo: Foo7962) : Foo7961 option =
        match foo with
        | Foo7962.Foo foo -> Some foo
        | Foo7962.Bar -> None
