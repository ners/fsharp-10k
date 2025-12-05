namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7249 =
    | Foo of Foo7248
    | Bar

[<RequireQualifiedAccess>]
module Foo7249 =
    let foo: Foo7249 = Foo7249.Foo Foo7248.foo

    let tryGetFoo (foo: Foo7249) : Foo7248 option =
        match foo with
        | Foo7249.Foo foo -> Some foo
        | Foo7249.Bar -> None
