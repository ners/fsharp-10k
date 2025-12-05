namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7846 =
    | Foo of Foo7845
    | Bar

[<RequireQualifiedAccess>]
module Foo7846 =
    let foo: Foo7846 = Foo7846.Foo Foo7845.foo

    let tryGetFoo (foo: Foo7846) : Foo7845 option =
        match foo with
        | Foo7846.Foo foo -> Some foo
        | Foo7846.Bar -> None
