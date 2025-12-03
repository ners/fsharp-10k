namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7032 = Foo of Foo7031 | Bar

[<RequireQualifiedAccess>]
module Foo7032 =
    let foo: Foo7032 = Foo7032.Foo Foo7031.foo
