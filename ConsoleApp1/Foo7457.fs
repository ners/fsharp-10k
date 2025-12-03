namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7457 = Foo of Foo7456 | Bar

[<RequireQualifiedAccess>]
module Foo7457 =
    let foo: Foo7457 = Foo7457.Foo Foo7456.foo
