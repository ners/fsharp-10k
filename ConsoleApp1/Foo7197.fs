namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7197 =
    | Foo of Foo7196
    | Bar

[<RequireQualifiedAccess>]
module Foo7197 =
    let foo: Foo7197 = Foo7197.Foo Foo7196.foo

    let tryGetFoo (foo: Foo7197) : Foo7196 option =
        match foo with
        | Foo7197.Foo foo -> Some foo
        | Foo7197.Bar -> None
