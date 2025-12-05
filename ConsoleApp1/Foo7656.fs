namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7656 =
    | Foo of Foo7655
    | Bar

[<RequireQualifiedAccess>]
module Foo7656 =
    let foo: Foo7656 = Foo7656.Foo Foo7655.foo

    let tryGetFoo (foo: Foo7656) : Foo7655 option =
        match foo with
        | Foo7656.Foo foo -> Some foo
        | Foo7656.Bar -> None
