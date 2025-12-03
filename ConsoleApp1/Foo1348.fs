namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1348 = Foo of Foo1347 | Bar

[<RequireQualifiedAccess>]
module Foo1348 =
    let foo: Foo1348 = Foo1348.Foo Foo1347.foo
