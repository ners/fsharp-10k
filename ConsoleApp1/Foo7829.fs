namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7829 = Foo of Foo7828 | Bar

[<RequireQualifiedAccess>]
module Foo7829 =
    let foo: Foo7829 = Foo7829.Foo Foo7828.foo
