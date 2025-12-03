namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5772 = Foo of Foo5771 | Bar

[<RequireQualifiedAccess>]
module Foo5772 =
    let foo: Foo5772 = Foo5772.Foo Foo5771.foo
