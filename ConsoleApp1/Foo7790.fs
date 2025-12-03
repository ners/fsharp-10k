namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7790 = Foo of Foo7789 | Bar

[<RequireQualifiedAccess>]
module Foo7790 =
    let foo: Foo7790 = Foo7790.Foo Foo7789.foo
