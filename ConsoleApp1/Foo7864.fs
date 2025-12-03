namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7864 = Foo of Foo7863 | Bar

[<RequireQualifiedAccess>]
module Foo7864 =
    let foo: Foo7864 = Foo7864.Foo Foo7863.foo
