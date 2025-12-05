namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7961 =
    | Foo of Foo7960
    | Bar

[<RequireQualifiedAccess>]
module Foo7961 =
    let foo: Foo7961 = Foo7961.Foo Foo7960.foo

    let tryGetFoo (foo: Foo7961) : Foo7960 option =
        match foo with
        | Foo7961.Foo foo -> Some foo
        | Foo7961.Bar -> None
