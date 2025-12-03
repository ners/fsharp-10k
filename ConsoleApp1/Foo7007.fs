namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7007 = Foo of Foo7006 | Bar

[<RequireQualifiedAccess>]
module Foo7007 =
    let foo: Foo7007 = Foo7007.Foo Foo7006.foo
