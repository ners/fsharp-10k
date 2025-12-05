namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7005 =
    | Foo of Foo7004
    | Bar

[<RequireQualifiedAccess>]
module Foo7005 =
    let foo: Foo7005 = Foo7005.Foo Foo7004.foo

    let tryGetFoo (foo: Foo7005) : Foo7004 option =
        match foo with
        | Foo7005.Foo foo -> Some foo
        | Foo7005.Bar -> None
