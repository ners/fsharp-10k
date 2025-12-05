namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7875 =
    | Foo of Foo7874
    | Bar

[<RequireQualifiedAccess>]
module Foo7875 =
    let foo: Foo7875 = Foo7875.Foo Foo7874.foo

    let tryGetFoo (foo: Foo7875) : Foo7874 option =
        match foo with
        | Foo7875.Foo foo -> Some foo
        | Foo7875.Bar -> None
