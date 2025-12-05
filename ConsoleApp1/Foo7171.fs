namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7171 =
    | Foo of Foo7170
    | Bar

[<RequireQualifiedAccess>]
module Foo7171 =
    let foo: Foo7171 = Foo7171.Foo Foo7170.foo

    let tryGetFoo (foo: Foo7171) : Foo7170 option =
        match foo with
        | Foo7171.Foo foo -> Some foo
        | Foo7171.Bar -> None
