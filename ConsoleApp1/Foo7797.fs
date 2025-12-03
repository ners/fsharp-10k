namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7797 = Foo of Foo7796 | Bar

[<RequireQualifiedAccess>]
module Foo7797 =
    let foo: Foo7797 = Foo7797.Foo Foo7796.foo
