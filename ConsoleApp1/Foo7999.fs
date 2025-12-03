namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7999 = Foo of Foo7998 | Bar

[<RequireQualifiedAccess>]
module Foo7999 =
    let foo: Foo7999 = Foo7999.Foo Foo7998.foo
