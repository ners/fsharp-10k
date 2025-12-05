namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7832 =
    | Foo of Foo7831
    | Bar

[<RequireQualifiedAccess>]
module Foo7832 =
    let foo: Foo7832 = Foo7832.Foo Foo7831.foo

    let tryGetFoo (foo: Foo7832) : Foo7831 option =
        match foo with
        | Foo7832.Foo foo -> Some foo
        | Foo7832.Bar -> None
