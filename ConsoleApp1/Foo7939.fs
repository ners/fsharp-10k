namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7939 =
    | Foo of Foo7938
    | Bar

[<RequireQualifiedAccess>]
module Foo7939 =
    let foo: Foo7939 = Foo7939.Foo Foo7938.foo

    let tryGetFoo (foo: Foo7939) : Foo7938 option =
        match foo with
        | Foo7939.Foo foo -> Some foo
        | Foo7939.Bar -> None
