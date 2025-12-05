namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7091 =
    | Foo of Foo7090
    | Bar

[<RequireQualifiedAccess>]
module Foo7091 =
    let foo: Foo7091 = Foo7091.Foo Foo7090.foo

    let tryGetFoo (foo: Foo7091) : Foo7090 option =
        match foo with
        | Foo7091.Foo foo -> Some foo
        | Foo7091.Bar -> None
