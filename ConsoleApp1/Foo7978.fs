namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7978 = Foo of Foo7977 | Bar

[<RequireQualifiedAccess>]
module Foo7978 =
    let foo: Foo7978 = Foo7978.Foo Foo7977.foo
