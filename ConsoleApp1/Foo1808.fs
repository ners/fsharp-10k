namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1808 = Foo of Foo1807 | Bar

[<RequireQualifiedAccess>]
module Foo1808 =
    let foo: Foo1808 = Foo1808.Foo Foo1807.foo
