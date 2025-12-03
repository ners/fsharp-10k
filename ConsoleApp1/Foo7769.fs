namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7769 = Foo of Foo7768 | Bar

[<RequireQualifiedAccess>]
module Foo7769 =
    let foo: Foo7769 = Foo7769.Foo Foo7768.foo
