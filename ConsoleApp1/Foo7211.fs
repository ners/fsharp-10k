namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7211 = Foo of Foo7210 | Bar

[<RequireQualifiedAccess>]
module Foo7211 =
    let foo: Foo7211 = Foo7211.Foo Foo7210.foo
