namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7789 = Foo of Foo7788 | Bar

[<RequireQualifiedAccess>]
module Foo7789 =
    let foo: Foo7789 = Foo7789.Foo Foo7788.foo
