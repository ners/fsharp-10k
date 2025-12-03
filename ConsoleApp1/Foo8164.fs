namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8164 = Foo of Foo8163 | Bar

[<RequireQualifiedAccess>]
module Foo8164 =
    let foo: Foo8164 = Foo8164.Foo Foo8163.foo
