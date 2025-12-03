namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7156 = Foo of Foo7155 | Bar

[<RequireQualifiedAccess>]
module Foo7156 =
    let foo: Foo7156 = Foo7156.Foo Foo7155.foo
