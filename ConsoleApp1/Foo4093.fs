namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4093 = Foo of Foo4092 | Bar

[<RequireQualifiedAccess>]
module Foo4093 =
    let foo: Foo4093 = Foo4093.Foo Foo4092.foo
