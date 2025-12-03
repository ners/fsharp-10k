namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7883 = Foo of Foo7882 | Bar

[<RequireQualifiedAccess>]
module Foo7883 =
    let foo: Foo7883 = Foo7883.Foo Foo7882.foo
