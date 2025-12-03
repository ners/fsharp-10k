namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7448 = Foo of Foo7447 | Bar

[<RequireQualifiedAccess>]
module Foo7448 =
    let foo: Foo7448 = Foo7448.Foo Foo7447.foo
