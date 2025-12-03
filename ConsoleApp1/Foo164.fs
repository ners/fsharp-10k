namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo164 = Foo of Foo163 | Bar

[<RequireQualifiedAccess>]
module Foo164 =
    let foo: Foo164 = Foo164.Foo Foo163.foo
