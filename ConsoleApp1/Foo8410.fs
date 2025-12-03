namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8410 = Foo of Foo8409 | Bar

[<RequireQualifiedAccess>]
module Foo8410 =
    let foo: Foo8410 = Foo8410.Foo Foo8409.foo
