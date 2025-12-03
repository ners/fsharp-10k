namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7916 = Foo of Foo7915 | Bar

[<RequireQualifiedAccess>]
module Foo7916 =
    let foo: Foo7916 = Foo7916.Foo Foo7915.foo
