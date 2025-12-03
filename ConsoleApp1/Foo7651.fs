namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7651 = Foo of Foo7650 | Bar

[<RequireQualifiedAccess>]
module Foo7651 =
    let foo: Foo7651 = Foo7651.Foo Foo7650.foo
