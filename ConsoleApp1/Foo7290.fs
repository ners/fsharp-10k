namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7290 =
    | Foo of Foo7289
    | Bar

[<RequireQualifiedAccess>]
module Foo7290 =
    let foo: Foo7290 = Foo7290.Foo Foo7289.foo

    let tryGetFoo (foo: Foo7290) : Foo7289 option =
        match foo with
        | Foo7290.Foo foo -> Some foo
        | Foo7290.Bar -> None
