namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7830 = Foo of Foo7829 | Bar

[<RequireQualifiedAccess>]
module Foo7830 =
    let foo: Foo7830 = Foo7830.Foo Foo7829.foo
