namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8192 = Foo of Foo8191 | Bar

[<RequireQualifiedAccess>]
module Foo8192 =
    let foo: Foo8192 = Foo8192.Foo Foo8191.foo
