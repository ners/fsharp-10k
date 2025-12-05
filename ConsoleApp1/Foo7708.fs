namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7708 =
    | Foo of Foo7707
    | Bar

[<RequireQualifiedAccess>]
module Foo7708 =
    let foo: Foo7708 = Foo7708.Foo Foo7707.foo

    let tryGetFoo (foo: Foo7708) : Foo7707 option =
        match foo with
        | Foo7708.Foo foo -> Some foo
        | Foo7708.Bar -> None
