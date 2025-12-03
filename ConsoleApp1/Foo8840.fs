namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8840 = Foo of Foo8839 | Bar

[<RequireQualifiedAccess>]
module Foo8840 =
    let foo: Foo8840 = Foo8840.Foo Foo8839.foo
