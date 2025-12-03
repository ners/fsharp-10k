namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7224 = Foo of Foo7223 | Bar

[<RequireQualifiedAccess>]
module Foo7224 =
    let foo: Foo7224 = Foo7224.Foo Foo7223.foo
