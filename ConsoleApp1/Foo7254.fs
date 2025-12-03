namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7254 = Foo of Foo7253 | Bar

[<RequireQualifiedAccess>]
module Foo7254 =
    let foo: Foo7254 = Foo7254.Foo Foo7253.foo
