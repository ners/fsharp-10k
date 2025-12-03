namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7380 = Foo of Foo7379 | Bar

[<RequireQualifiedAccess>]
module Foo7380 =
    let foo: Foo7380 = Foo7380.Foo Foo7379.foo
