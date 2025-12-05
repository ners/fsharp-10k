namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7006 =
    | Foo of Foo7005
    | Bar

[<RequireQualifiedAccess>]
module Foo7006 =
    let foo: Foo7006 = Foo7006.Foo Foo7005.foo

    let tryGetFoo (foo: Foo7006) : Foo7005 option =
        match foo with
        | Foo7006.Foo foo -> Some foo
        | Foo7006.Bar -> None
