namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7831 =
    | Foo of Foo7830
    | Bar

[<RequireQualifiedAccess>]
module Foo7831 =
    let foo: Foo7831 = Foo7831.Foo Foo7830.foo

    let tryGetFoo (foo: Foo7831) : Foo7830 option =
        match foo with
        | Foo7831.Foo foo -> Some foo
        | Foo7831.Bar -> None
