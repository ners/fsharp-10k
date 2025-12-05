namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7423 =
    | Foo of Foo7422
    | Bar

[<RequireQualifiedAccess>]
module Foo7423 =
    let foo: Foo7423 = Foo7423.Foo Foo7422.foo

    let tryGetFoo (foo: Foo7423) : Foo7422 option =
        match foo with
        | Foo7423.Foo foo -> Some foo
        | Foo7423.Bar -> None
