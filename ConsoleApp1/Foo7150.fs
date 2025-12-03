namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7150 = Foo of Foo7149 | Bar

[<RequireQualifiedAccess>]
module Foo7150 =
    let foo: Foo7150 = Foo7150.Foo Foo7149.foo
