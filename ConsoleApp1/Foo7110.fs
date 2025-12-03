namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7110 = Foo of Foo7109 | Bar

[<RequireQualifiedAccess>]
module Foo7110 =
    let foo: Foo7110 = Foo7110.Foo Foo7109.foo
