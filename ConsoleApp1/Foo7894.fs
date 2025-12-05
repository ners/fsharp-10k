namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7894 =
    | Foo of Foo7893
    | Bar

[<RequireQualifiedAccess>]
module Foo7894 =
    let foo: Foo7894 = Foo7894.Foo Foo7893.foo

    let tryGetFoo (foo: Foo7894) : Foo7893 option =
        match foo with
        | Foo7894.Foo foo -> Some foo
        | Foo7894.Bar -> None
