namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7170 =
    | Foo of Foo7169
    | Bar

[<RequireQualifiedAccess>]
module Foo7170 =
    let foo: Foo7170 = Foo7170.Foo Foo7169.foo

    let tryGetFoo (foo: Foo7170) : Foo7169 option =
        match foo with
        | Foo7170.Foo foo -> Some foo
        | Foo7170.Bar -> None
