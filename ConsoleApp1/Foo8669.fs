namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8669 = Foo of Foo8668 | Bar

[<RequireQualifiedAccess>]
module Foo8669 =
    let foo: Foo8669 = Foo8669.Foo Foo8668.foo
