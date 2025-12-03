namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo163 = Foo of Foo162 | Bar

[<RequireQualifiedAccess>]
module Foo163 =
    let foo: Foo163 = Foo163.Foo Foo162.foo
