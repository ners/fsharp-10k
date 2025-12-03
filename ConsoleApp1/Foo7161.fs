namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7161 = Foo of Foo7160 | Bar

[<RequireQualifiedAccess>]
module Foo7161 =
    let foo: Foo7161 = Foo7161.Foo Foo7160.foo
