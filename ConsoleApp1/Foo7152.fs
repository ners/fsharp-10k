namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7152 =
    | Foo of Foo7151
    | Bar

[<RequireQualifiedAccess>]
module Foo7152 =
    let foo: Foo7152 = Foo7152.Foo Foo7151.foo

    let tryGetFoo (foo: Foo7152) : Foo7151 option =
        match foo with
        | Foo7152.Foo foo -> Some foo
        | Foo7152.Bar -> None
