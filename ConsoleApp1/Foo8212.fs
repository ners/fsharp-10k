namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8212 = Foo of Foo8211 | Bar

[<RequireQualifiedAccess>]
module Foo8212 =
    let foo: Foo8212 = Foo8212.Foo Foo8211.foo
