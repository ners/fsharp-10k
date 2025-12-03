namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4832 = Foo of Foo4831 | Bar

[<RequireQualifiedAccess>]
module Foo4832 =
    let foo: Foo4832 = Foo4832.Foo Foo4831.foo
