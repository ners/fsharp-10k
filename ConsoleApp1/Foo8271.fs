namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8271 = Foo of Foo8270 | Bar

[<RequireQualifiedAccess>]
module Foo8271 =
    let foo: Foo8271 = Foo8271.Foo Foo8270.foo
