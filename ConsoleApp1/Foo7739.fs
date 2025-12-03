namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7739 = Foo of Foo7738 | Bar

[<RequireQualifiedAccess>]
module Foo7739 =
    let foo: Foo7739 = Foo7739.Foo Foo7738.foo
