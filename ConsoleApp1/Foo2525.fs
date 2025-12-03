namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2525 = Foo of Foo2524 | Bar

[<RequireQualifiedAccess>]
module Foo2525 =
    let foo: Foo2525 = Foo2525.Foo Foo2524.foo
