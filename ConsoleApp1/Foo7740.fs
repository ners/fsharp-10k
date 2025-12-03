namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7740 = Foo of Foo7739 | Bar

[<RequireQualifiedAccess>]
module Foo7740 =
    let foo: Foo7740 = Foo7740.Foo Foo7739.foo
