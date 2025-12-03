namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4238 = Foo of Foo4237 | Bar

[<RequireQualifiedAccess>]
module Foo4238 =
    let foo: Foo4238 = Foo4238.Foo Foo4237.foo
