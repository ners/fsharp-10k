namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7843 =
    | Foo of Foo7842
    | Bar

[<RequireQualifiedAccess>]
module Foo7843 =
    let foo: Foo7843 = Foo7843.Foo Foo7842.foo

    let tryGetFoo (foo: Foo7843) : Foo7842 option =
        match foo with
        | Foo7843.Foo foo -> Some foo
        | Foo7843.Bar -> None
