namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7121 = Foo of Foo7120 | Bar

[<RequireQualifiedAccess>]
module Foo7121 =
    let foo: Foo7121 = Foo7121.Foo Foo7120.foo
