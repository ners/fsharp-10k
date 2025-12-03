namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7447 = Foo of Foo7446 | Bar

[<RequireQualifiedAccess>]
module Foo7447 =
    let foo: Foo7447 = Foo7447.Foo Foo7446.foo
