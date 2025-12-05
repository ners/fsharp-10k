namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7262 =
    | Foo of Foo7261
    | Bar

[<RequireQualifiedAccess>]
module Foo7262 =
    let foo: Foo7262 = Foo7262.Foo Foo7261.foo

    let tryGetFoo (foo: Foo7262) : Foo7261 option =
        match foo with
        | Foo7262.Foo foo -> Some foo
        | Foo7262.Bar -> None
