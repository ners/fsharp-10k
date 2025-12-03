namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4912 = Foo of Foo4911 | Bar

[<RequireQualifiedAccess>]
module Foo4912 =
    let foo: Foo4912 = Foo4912.Foo Foo4911.foo
