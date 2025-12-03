namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6831 = Foo of Foo6830 | Bar

[<RequireQualifiedAccess>]
module Foo6831 =
    let foo: Foo6831 = Foo6831.Foo Foo6830.foo
