namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7371 = Foo of Foo7370 | Bar

[<RequireQualifiedAccess>]
module Foo7371 =
    let foo: Foo7371 = Foo7371.Foo Foo7370.foo
