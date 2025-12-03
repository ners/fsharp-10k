namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1402 = Foo of Foo1401 | Bar

[<RequireQualifiedAccess>]
module Foo1402 =
    let foo: Foo1402 = Foo1402.Foo Foo1401.foo
