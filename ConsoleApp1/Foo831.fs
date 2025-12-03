namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo831 = Foo of Foo830 | Bar

[<RequireQualifiedAccess>]
module Foo831 =
    let foo: Foo831 = Foo831.Foo Foo830.foo
