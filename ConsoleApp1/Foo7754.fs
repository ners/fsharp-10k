namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7754 =
    | Foo of Foo7753
    | Bar

[<RequireQualifiedAccess>]
module Foo7754 =
    let foo: Foo7754 = Foo7754.Foo Foo7753.foo

    let tryGetFoo (foo: Foo7754) : Foo7753 option =
        match foo with
        | Foo7754.Foo foo -> Some foo
        | Foo7754.Bar -> None
