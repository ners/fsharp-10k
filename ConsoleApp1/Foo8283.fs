namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8283 = Foo of Foo8282 | Bar

[<RequireQualifiedAccess>]
module Foo8283 =
    let foo: Foo8283 = Foo8283.Foo Foo8282.foo
