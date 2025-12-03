namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7140 = Foo of Foo7139 | Bar

[<RequireQualifiedAccess>]
module Foo7140 =
    let foo: Foo7140 = Foo7140.Foo Foo7139.foo
