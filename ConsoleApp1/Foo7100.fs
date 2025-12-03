namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7100 = Foo of Foo7099 | Bar

[<RequireQualifiedAccess>]
module Foo7100 =
    let foo: Foo7100 = Foo7100.Foo Foo7099.foo
