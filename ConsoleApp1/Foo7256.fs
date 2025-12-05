namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7256 =
    | Foo of Foo7255
    | Bar

[<RequireQualifiedAccess>]
module Foo7256 =
    let foo: Foo7256 = Foo7256.Foo Foo7255.foo

    let tryGetFoo (foo: Foo7256) : Foo7255 option =
        match foo with
        | Foo7256.Foo foo -> Some foo
        | Foo7256.Bar -> None
