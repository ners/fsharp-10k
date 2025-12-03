namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8032 = Foo of Foo8031 | Bar

[<RequireQualifiedAccess>]
module Foo8032 =
    let foo: Foo8032 = Foo8032.Foo Foo8031.foo
