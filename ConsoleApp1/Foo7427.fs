namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7427 = Foo of Foo7426 | Bar

[<RequireQualifiedAccess>]
module Foo7427 =
    let foo: Foo7427 = Foo7427.Foo Foo7426.foo
