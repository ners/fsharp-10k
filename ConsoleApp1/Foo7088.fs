namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7088 =
    | Foo of Foo7087
    | Bar

[<RequireQualifiedAccess>]
module Foo7088 =
    let foo: Foo7088 = Foo7088.Foo Foo7087.foo

    let tryGetFoo (foo: Foo7088) : Foo7087 option =
        match foo with
        | Foo7088.Foo foo -> Some foo
        | Foo7088.Bar -> None
