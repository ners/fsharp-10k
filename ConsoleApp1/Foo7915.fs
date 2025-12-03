namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7915 = Foo of Foo7914 | Bar

[<RequireQualifiedAccess>]
module Foo7915 =
    let foo: Foo7915 = Foo7915.Foo Foo7914.foo
