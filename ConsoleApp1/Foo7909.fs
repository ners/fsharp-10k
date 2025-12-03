namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7909 = Foo of Foo7908 | Bar

[<RequireQualifiedAccess>]
module Foo7909 =
    let foo: Foo7909 = Foo7909.Foo Foo7908.foo
