namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7007 =
    | Foo of Foo7006
    | Bar

[<RequireQualifiedAccess>]
module Foo7007 =
    let foo: Foo7007 = Foo7007.Foo Foo7006.foo

    let tryGetFoo (foo: Foo7007) : Foo7006 option =
        match foo with
        | Foo7007.Foo foo -> Some foo
        | Foo7007.Bar -> None
