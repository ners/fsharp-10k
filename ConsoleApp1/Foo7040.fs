namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7040 =
    | Foo of Foo7039
    | Bar

[<RequireQualifiedAccess>]
module Foo7040 =
    let foo: Foo7040 = Foo7040.Foo Foo7039.foo

    let tryGetFoo (foo: Foo7040) : Foo7039 option =
        match foo with
        | Foo7040.Foo foo -> Some foo
        | Foo7040.Bar -> None
