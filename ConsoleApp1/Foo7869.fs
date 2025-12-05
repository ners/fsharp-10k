namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7869 =
    | Foo of Foo7868
    | Bar

[<RequireQualifiedAccess>]
module Foo7869 =
    let foo: Foo7869 = Foo7869.Foo Foo7868.foo

    let tryGetFoo (foo: Foo7869) : Foo7868 option =
        match foo with
        | Foo7869.Foo foo -> Some foo
        | Foo7869.Bar -> None
