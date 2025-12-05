namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7149 =
    | Foo of Foo7148
    | Bar

[<RequireQualifiedAccess>]
module Foo7149 =
    let foo: Foo7149 = Foo7149.Foo Foo7148.foo

    let tryGetFoo (foo: Foo7149) : Foo7148 option =
        match foo with
        | Foo7149.Foo foo -> Some foo
        | Foo7149.Bar -> None
