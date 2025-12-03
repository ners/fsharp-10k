namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7011 = Foo of Foo7010 | Bar

[<RequireQualifiedAccess>]
module Foo7011 =
    let foo: Foo7011 = Foo7011.Foo Foo7010.foo
