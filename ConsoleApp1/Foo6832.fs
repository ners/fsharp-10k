namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6832 = Foo of Foo6831 | Bar

[<RequireQualifiedAccess>]
module Foo6832 =
    let foo: Foo6832 = Foo6832.Foo Foo6831.foo
