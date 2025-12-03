namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7831 = Foo of Foo7830 | Bar

[<RequireQualifiedAccess>]
module Foo7831 =
    let foo: Foo7831 = Foo7831.Foo Foo7830.foo
