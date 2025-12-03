namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1403 = Foo of Foo1402 | Bar

[<RequireQualifiedAccess>]
module Foo1403 =
    let foo: Foo1403 = Foo1403.Foo Foo1402.foo
