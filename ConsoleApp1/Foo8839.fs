namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8839 = Foo of Foo8838 | Bar

[<RequireQualifiedAccess>]
module Foo8839 =
    let foo: Foo8839 = Foo8839.Foo Foo8838.foo
