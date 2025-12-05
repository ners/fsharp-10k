namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7391 =
    | Foo of Foo7390
    | Bar

[<RequireQualifiedAccess>]
module Foo7391 =
    let foo: Foo7391 = Foo7391.Foo Foo7390.foo

    let tryGetFoo (foo: Foo7391) : Foo7390 option =
        match foo with
        | Foo7391.Foo foo -> Some foo
        | Foo7391.Bar -> None
