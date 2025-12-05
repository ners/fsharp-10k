namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7239 =
    | Foo of Foo7238
    | Bar

[<RequireQualifiedAccess>]
module Foo7239 =
    let foo: Foo7239 = Foo7239.Foo Foo7238.foo

    let tryGetFoo (foo: Foo7239) : Foo7238 option =
        match foo with
        | Foo7239.Foo foo -> Some foo
        | Foo7239.Bar -> None
