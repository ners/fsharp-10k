namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7888 =
    | Foo of Foo7887
    | Bar

[<RequireQualifiedAccess>]
module Foo7888 =
    let foo: Foo7888 = Foo7888.Foo Foo7887.foo

    let tryGetFoo (foo: Foo7888) : Foo7887 option =
        match foo with
        | Foo7888.Foo foo -> Some foo
        | Foo7888.Bar -> None
