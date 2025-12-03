namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6616 = Foo of Foo6615 | Bar

[<RequireQualifiedAccess>]
module Foo6616 =
    let foo: Foo6616 = Foo6616.Foo Foo6615.foo
