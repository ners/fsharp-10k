namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7953 =
    | Foo of Foo7952
    | Bar

[<RequireQualifiedAccess>]
module Foo7953 =
    let foo: Foo7953 = Foo7953.Foo Foo7952.foo

    let tryGetFoo (foo: Foo7953) : Foo7952 option =
        match foo with
        | Foo7953.Foo foo -> Some foo
        | Foo7953.Bar -> None
