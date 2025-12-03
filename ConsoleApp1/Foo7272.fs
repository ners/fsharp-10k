namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7272 = Foo of Foo7271 | Bar

[<RequireQualifiedAccess>]
module Foo7272 =
    let foo: Foo7272 = Foo7272.Foo Foo7271.foo
