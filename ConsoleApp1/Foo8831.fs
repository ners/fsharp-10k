namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8831 = Foo of Foo8830 | Bar

[<RequireQualifiedAccess>]
module Foo8831 =
    let foo: Foo8831 = Foo8831.Foo Foo8830.foo
