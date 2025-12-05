namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7993 =
    | Foo of Foo7992
    | Bar

[<RequireQualifiedAccess>]
module Foo7993 =
    let foo: Foo7993 = Foo7993.Foo Foo7992.foo

    let tryGetFoo (foo: Foo7993) : Foo7992 option =
        match foo with
        | Foo7993.Foo foo -> Some foo
        | Foo7993.Bar -> None
