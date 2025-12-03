namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8832 = Foo of Foo8831 | Bar

[<RequireQualifiedAccess>]
module Foo8832 =
    let foo: Foo8832 = Foo8832.Foo Foo8831.foo
