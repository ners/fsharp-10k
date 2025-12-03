namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo832 = Foo of Foo831 | Bar

[<RequireQualifiedAccess>]
module Foo832 =
    let foo: Foo832 = Foo832.Foo Foo831.foo
