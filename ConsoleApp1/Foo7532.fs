namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7532 = Foo of Foo7531 | Bar

[<RequireQualifiedAccess>]
module Foo7532 =
    let foo: Foo7532 = Foo7532.Foo Foo7531.foo
