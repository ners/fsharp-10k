namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7276 = Foo of Foo7275 | Bar

[<RequireQualifiedAccess>]
module Foo7276 =
    let foo: Foo7276 = Foo7276.Foo Foo7275.foo
