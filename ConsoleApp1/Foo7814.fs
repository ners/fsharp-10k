namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7814 = Foo of Foo7813 | Bar

[<RequireQualifiedAccess>]
module Foo7814 =
    let foo: Foo7814 = Foo7814.Foo Foo7813.foo
