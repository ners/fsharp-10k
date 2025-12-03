namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8573 = Foo of Foo8572 | Bar

[<RequireQualifiedAccess>]
module Foo8573 =
    let foo: Foo8573 = Foo8573.Foo Foo8572.foo
