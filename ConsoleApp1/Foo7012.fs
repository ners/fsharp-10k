namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7012 = Foo of Foo7011 | Bar

[<RequireQualifiedAccess>]
module Foo7012 =
    let foo: Foo7012 = Foo7012.Foo Foo7011.foo
