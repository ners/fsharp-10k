namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7222 =
    | Foo of Foo7221
    | Bar

[<RequireQualifiedAccess>]
module Foo7222 =
    let foo: Foo7222 = Foo7222.Foo Foo7221.foo

    let tryGetFoo (foo: Foo7222) : Foo7221 option =
        match foo with
        | Foo7222.Foo foo -> Some foo
        | Foo7222.Bar -> None
