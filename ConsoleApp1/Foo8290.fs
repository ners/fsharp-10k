namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8290 = Foo of Foo8289 | Bar

[<RequireQualifiedAccess>]
module Foo8290 =
    let foo: Foo8290 = Foo8290.Foo Foo8289.foo
