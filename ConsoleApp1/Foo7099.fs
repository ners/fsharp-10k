namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7099 = Foo of Foo7098 | Bar

[<RequireQualifiedAccess>]
module Foo7099 =
    let foo: Foo7099 = Foo7099.Foo Foo7098.foo
