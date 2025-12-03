namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7759 = Foo of Foo7758 | Bar

[<RequireQualifiedAccess>]
module Foo7759 =
    let foo: Foo7759 = Foo7759.Foo Foo7758.foo
