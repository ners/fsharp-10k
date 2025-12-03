namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7783 = Foo of Foo7782 | Bar

[<RequireQualifiedAccess>]
module Foo7783 =
    let foo: Foo7783 = Foo7783.Foo Foo7782.foo
