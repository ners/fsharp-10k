namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6273 = Foo of Foo6272 | Bar

[<RequireQualifiedAccess>]
module Foo6273 =
    let foo: Foo6273 = Foo6273.Foo Foo6272.foo
