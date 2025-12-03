namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1324 = Foo of Foo1323 | Bar

[<RequireQualifiedAccess>]
module Foo1324 =
    let foo: Foo1324 = Foo1324.Foo Foo1323.foo
