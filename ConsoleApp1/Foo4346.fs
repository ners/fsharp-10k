namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4346 = Foo of Foo4345 | Bar

[<RequireQualifiedAccess>]
module Foo4346 =
    let foo: Foo4346 = Foo4346.Foo Foo4345.foo
