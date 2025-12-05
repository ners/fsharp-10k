namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7499 =
    | Foo of Foo7498
    | Bar

[<RequireQualifiedAccess>]
module Foo7499 =
    let foo: Foo7499 = Foo7499.Foo Foo7498.foo

    let tryGetFoo (foo: Foo7499) : Foo7498 option =
        match foo with
        | Foo7499.Foo foo -> Some foo
        | Foo7499.Bar -> None
