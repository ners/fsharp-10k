namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7315 =
    | Foo of Foo7314
    | Bar

[<RequireQualifiedAccess>]
module Foo7315 =
    let foo: Foo7315 = Foo7315.Foo Foo7314.foo

    let tryGetFoo (foo: Foo7315) : Foo7314 option =
        match foo with
        | Foo7315.Foo foo -> Some foo
        | Foo7315.Bar -> None
