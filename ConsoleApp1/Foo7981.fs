namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7981 = Foo of Foo7980 | Bar

[<RequireQualifiedAccess>]
module Foo7981 =
    let foo: Foo7981 = Foo7981.Foo Foo7980.foo
