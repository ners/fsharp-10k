namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7213 =
    | Foo of Foo7212
    | Bar

[<RequireQualifiedAccess>]
module Foo7213 =
    let foo: Foo7213 = Foo7213.Foo Foo7212.foo

    let tryGetFoo (foo: Foo7213) : Foo7212 option =
        match foo with
        | Foo7213.Foo foo -> Some foo
        | Foo7213.Bar -> None
