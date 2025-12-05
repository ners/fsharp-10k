namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7428 =
    | Foo of Foo7427
    | Bar

[<RequireQualifiedAccess>]
module Foo7428 =
    let foo: Foo7428 = Foo7428.Foo Foo7427.foo

    let tryGetFoo (foo: Foo7428) : Foo7427 option =
        match foo with
        | Foo7428.Foo foo -> Some foo
        | Foo7428.Bar -> None
