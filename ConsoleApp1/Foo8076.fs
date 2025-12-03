namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8076 = Foo of Foo8075 | Bar

[<RequireQualifiedAccess>]
module Foo8076 =
    let foo: Foo8076 = Foo8076.Foo Foo8075.foo
