namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7815 = Foo of Foo7814 | Bar

[<RequireQualifiedAccess>]
module Foo7815 =
    let foo: Foo7815 = Foo7815.Foo Foo7814.foo
