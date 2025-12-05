namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7032 =
    | Foo of Foo7031
    | Bar

[<RequireQualifiedAccess>]
module Foo7032 =
    let foo: Foo7032 = Foo7032.Foo Foo7031.foo

    let tryGetFoo (foo: Foo7032) : Foo7031 option =
        match foo with
        | Foo7032.Foo foo -> Some foo
        | Foo7032.Bar -> None
