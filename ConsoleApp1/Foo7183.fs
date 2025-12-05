namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7183 =
    | Foo of Foo7182
    | Bar

[<RequireQualifiedAccess>]
module Foo7183 =
    let foo: Foo7183 = Foo7183.Foo Foo7182.foo

    let tryGetFoo (foo: Foo7183) : Foo7182 option =
        match foo with
        | Foo7183.Foo foo -> Some foo
        | Foo7183.Bar -> None
