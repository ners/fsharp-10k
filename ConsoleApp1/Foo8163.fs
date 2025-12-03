namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8163 = Foo of Foo8162 | Bar

[<RequireQualifiedAccess>]
module Foo8163 =
    let foo: Foo8163 = Foo8163.Foo Foo8162.foo
