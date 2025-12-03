namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7652 = Foo of Foo7651 | Bar

[<RequireQualifiedAccess>]
module Foo7652 =
    let foo: Foo7652 = Foo7652.Foo Foo7651.foo
