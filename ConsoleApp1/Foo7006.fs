namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7006 = Foo of Foo7005 | Bar

[<RequireQualifiedAccess>]
module Foo7006 =
    let foo: Foo7006 = Foo7006.Foo Foo7005.foo
