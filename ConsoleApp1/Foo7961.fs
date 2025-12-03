namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7961 = Foo of Foo7960 | Bar

[<RequireQualifiedAccess>]
module Foo7961 =
    let foo: Foo7961 = Foo7961.Foo Foo7960.foo
