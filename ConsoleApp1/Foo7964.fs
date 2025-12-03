namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7964 = Foo of Foo7963 | Bar

[<RequireQualifiedAccess>]
module Foo7964 =
    let foo: Foo7964 = Foo7964.Foo Foo7963.foo
