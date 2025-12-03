namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4898 = Foo of Foo4897 | Bar

[<RequireQualifiedAccess>]
module Foo4898 =
    let foo: Foo4898 = Foo4898.Foo Foo4897.foo
