namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7047 = Foo of Foo7046 | Bar

[<RequireQualifiedAccess>]
module Foo7047 =
    let foo: Foo7047 = Foo7047.Foo Foo7046.foo
