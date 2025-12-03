namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7845 = Foo of Foo7844 | Bar

[<RequireQualifiedAccess>]
module Foo7845 =
    let foo: Foo7845 = Foo7845.Foo Foo7844.foo
