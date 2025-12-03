namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8668 = Foo of Foo8667 | Bar

[<RequireQualifiedAccess>]
module Foo8668 =
    let foo: Foo8668 = Foo8668.Foo Foo8667.foo
