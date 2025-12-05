namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7767 =
    | Foo of Foo7766
    | Bar

[<RequireQualifiedAccess>]
module Foo7767 =
    let foo: Foo7767 = Foo7767.Foo Foo7766.foo

    let tryGetFoo (foo: Foo7767) : Foo7766 option =
        match foo with
        | Foo7767.Foo foo -> Some foo
        | Foo7767.Bar -> None
