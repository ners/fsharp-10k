namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7865 = Foo of Foo7864 | Bar

[<RequireQualifiedAccess>]
module Foo7865 =
    let foo: Foo7865 = Foo7865.Foo Foo7864.foo
