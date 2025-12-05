namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7397 =
    | Foo of Foo7396
    | Bar

[<RequireQualifiedAccess>]
module Foo7397 =
    let foo: Foo7397 = Foo7397.Foo Foo7396.foo

    let tryGetFoo (foo: Foo7397) : Foo7396 option =
        match foo with
        | Foo7397.Foo foo -> Some foo
        | Foo7397.Bar -> None
