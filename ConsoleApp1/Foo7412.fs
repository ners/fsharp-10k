namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7412 =
    | Foo of Foo7411
    | Bar

[<RequireQualifiedAccess>]
module Foo7412 =
    let foo: Foo7412 = Foo7412.Foo Foo7411.foo

    let tryGetFoo (foo: Foo7412) : Foo7411 option =
        match foo with
        | Foo7412.Foo foo -> Some foo
        | Foo7412.Bar -> None
