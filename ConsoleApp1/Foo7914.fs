namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7914 = Foo of Foo7913 | Bar

[<RequireQualifiedAccess>]
module Foo7914 =
    let foo: Foo7914 = Foo7914.Foo Foo7913.foo
