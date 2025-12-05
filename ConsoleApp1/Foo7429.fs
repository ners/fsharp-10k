namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7429 =
    | Foo of Foo7428
    | Bar

[<RequireQualifiedAccess>]
module Foo7429 =
    let foo: Foo7429 = Foo7429.Foo Foo7428.foo

    let tryGetFoo (foo: Foo7429) : Foo7428 option =
        match foo with
        | Foo7429.Foo foo -> Some foo
        | Foo7429.Bar -> None
