namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7155 = Foo of Foo7154 | Bar

[<RequireQualifiedAccess>]
module Foo7155 =
    let foo: Foo7155 = Foo7155.Foo Foo7154.foo
