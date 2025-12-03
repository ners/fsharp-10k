namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7177 = Foo of Foo7176 | Bar

[<RequireQualifiedAccess>]
module Foo7177 =
    let foo: Foo7177 = Foo7177.Foo Foo7176.foo
