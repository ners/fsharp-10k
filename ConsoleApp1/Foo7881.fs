namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7881 =
    | Foo of Foo7880
    | Bar

[<RequireQualifiedAccess>]
module Foo7881 =
    let foo: Foo7881 = Foo7881.Foo Foo7880.foo

    let tryGetFoo (foo: Foo7881) : Foo7880 option =
        match foo with
        | Foo7881.Foo foo -> Some foo
        | Foo7881.Bar -> None
