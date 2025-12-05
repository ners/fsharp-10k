namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7825 =
    | Foo of Foo7824
    | Bar

[<RequireQualifiedAccess>]
module Foo7825 =
    let foo: Foo7825 = Foo7825.Foo Foo7824.foo

    let tryGetFoo (foo: Foo7825) : Foo7824 option =
        match foo with
        | Foo7825.Foo foo -> Some foo
        | Foo7825.Bar -> None
