namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1359 = Foo of Foo1358 | Bar

[<RequireQualifiedAccess>]
module Foo1359 =
    let foo: Foo1359 = Foo1359.Foo Foo1358.foo
