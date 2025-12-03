namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7807 = Foo of Foo7806 | Bar

[<RequireQualifiedAccess>]
module Foo7807 =
    let foo: Foo7807 = Foo7807.Foo Foo7806.foo
