namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7650 = Foo of Foo7649 | Bar

[<RequireQualifiedAccess>]
module Foo7650 =
    let foo: Foo7650 = Foo7650.Foo Foo7649.foo
