namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7044 =
    | Foo of Foo7043
    | Bar

[<RequireQualifiedAccess>]
module Foo7044 =
    let foo: Foo7044 = Foo7044.Foo Foo7043.foo

    let tryGetFoo (foo: Foo7044) : Foo7043 option =
        match foo with
        | Foo7044.Foo foo -> Some foo
        | Foo7044.Bar -> None
