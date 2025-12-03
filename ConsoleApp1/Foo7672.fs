namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7672 = Foo of Foo7671 | Bar

[<RequireQualifiedAccess>]
module Foo7672 =
    let foo: Foo7672 = Foo7672.Foo Foo7671.foo
