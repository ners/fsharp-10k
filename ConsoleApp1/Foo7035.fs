namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7035 =
    | Foo of Foo7034
    | Bar

[<RequireQualifiedAccess>]
module Foo7035 =
    let foo: Foo7035 = Foo7035.Foo Foo7034.foo

    let tryGetFoo (foo: Foo7035) : Foo7034 option =
        match foo with
        | Foo7035.Foo foo -> Some foo
        | Foo7035.Bar -> None
