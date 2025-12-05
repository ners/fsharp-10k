namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7447 =
    | Foo of Foo7446
    | Bar

[<RequireQualifiedAccess>]
module Foo7447 =
    let foo: Foo7447 = Foo7447.Foo Foo7446.foo

    let tryGetFoo (foo: Foo7447) : Foo7446 option =
        match foo with
        | Foo7447.Foo foo -> Some foo
        | Foo7447.Bar -> None
