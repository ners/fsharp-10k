namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7910 = Foo of Foo7909 | Bar

[<RequireQualifiedAccess>]
module Foo7910 =
    let foo: Foo7910 = Foo7910.Foo Foo7909.foo
