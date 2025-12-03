namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7841 = Foo of Foo7840 | Bar

[<RequireQualifiedAccess>]
module Foo7841 =
    let foo: Foo7841 = Foo7841.Foo Foo7840.foo
