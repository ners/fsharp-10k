namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7312 = Foo of Foo7311 | Bar

[<RequireQualifiedAccess>]
module Foo7312 =
    let foo: Foo7312 = Foo7312.Foo Foo7311.foo
