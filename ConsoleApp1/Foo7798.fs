namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7798 =
    | Foo of Foo7797
    | Bar

[<RequireQualifiedAccess>]
module Foo7798 =
    let foo: Foo7798 = Foo7798.Foo Foo7797.foo

    let tryGetFoo (foo: Foo7798) : Foo7797 option =
        match foo with
        | Foo7798.Foo foo -> Some foo
        | Foo7798.Bar -> None
