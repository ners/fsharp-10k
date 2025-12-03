namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo255 = Foo of Foo254 | Bar

[<RequireQualifiedAccess>]
module Foo255 =
    let foo: Foo255 = Foo255.Foo Foo254.foo
