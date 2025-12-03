namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7882 = Foo of Foo7881 | Bar

[<RequireQualifiedAccess>]
module Foo7882 =
    let foo: Foo7882 = Foo7882.Foo Foo7881.foo
