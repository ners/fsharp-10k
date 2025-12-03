namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo400 = Foo of Foo399 | Bar

[<RequireQualifiedAccess>]
module Foo400 =
    let foo: Foo400 = Foo400.Foo Foo399.foo
