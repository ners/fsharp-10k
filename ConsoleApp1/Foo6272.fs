namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6272 = Foo of Foo6271 | Bar

[<RequireQualifiedAccess>]
module Foo6272 =
    let foo: Foo6272 = Foo6272.Foo Foo6271.foo
