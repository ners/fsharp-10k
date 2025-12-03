namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7526 = Foo of Foo7525 | Bar

[<RequireQualifiedAccess>]
module Foo7526 =
    let foo: Foo7526 = Foo7526.Foo Foo7525.foo
