namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7103 =
    | Foo of Foo7102
    | Bar

[<RequireQualifiedAccess>]
module Foo7103 =
    let foo: Foo7103 = Foo7103.Foo Foo7102.foo

    let tryGetFoo (foo: Foo7103) : Foo7102 option =
        match foo with
        | Foo7103.Foo foo -> Some foo
        | Foo7103.Bar -> None
