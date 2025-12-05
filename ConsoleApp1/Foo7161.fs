namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7161 =
    | Foo of Foo7160
    | Bar

[<RequireQualifiedAccess>]
module Foo7161 =
    let foo: Foo7161 = Foo7161.Foo Foo7160.foo

    let tryGetFoo (foo: Foo7161) : Foo7160 option =
        match foo with
        | Foo7161.Foo foo -> Some foo
        | Foo7161.Bar -> None
