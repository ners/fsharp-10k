namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7116 = Foo of Foo7115 | Bar

[<RequireQualifiedAccess>]
module Foo7116 =
    let foo: Foo7116 = Foo7116.Foo Foo7115.foo
