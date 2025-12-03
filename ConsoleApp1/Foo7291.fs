namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7291 = Foo of Foo7290 | Bar

[<RequireQualifiedAccess>]
module Foo7291 =
    let foo: Foo7291 = Foo7291.Foo Foo7290.foo
