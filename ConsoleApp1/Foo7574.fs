namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7574 = Foo of Foo7573 | Bar

[<RequireQualifiedAccess>]
module Foo7574 =
    let foo: Foo7574 = Foo7574.Foo Foo7573.foo
