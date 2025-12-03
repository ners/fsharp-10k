namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7766 = Foo of Foo7765 | Bar

[<RequireQualifiedAccess>]
module Foo7766 =
    let foo: Foo7766 = Foo7766.Foo Foo7765.foo
