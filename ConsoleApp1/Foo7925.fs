namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7925 = Foo of Foo7924 | Bar

[<RequireQualifiedAccess>]
module Foo7925 =
    let foo: Foo7925 = Foo7925.Foo Foo7924.foo
