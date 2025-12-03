namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7888 = Foo of Foo7887 | Bar

[<RequireQualifiedAccess>]
module Foo7888 =
    let foo: Foo7888 = Foo7888.Foo Foo7887.foo
