namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7792 =
    | Foo of Foo7791
    | Bar

[<RequireQualifiedAccess>]
module Foo7792 =
    let foo: Foo7792 = Foo7792.Foo Foo7791.foo

    let tryGetFoo (foo: Foo7792) : Foo7791 option =
        match foo with
        | Foo7792.Foo foo -> Some foo
        | Foo7792.Bar -> None
