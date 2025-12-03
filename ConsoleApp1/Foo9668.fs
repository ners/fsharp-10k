namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9668 = Foo of Foo9667 | Bar

[<RequireQualifiedAccess>]
module Foo9668 =
    let foo: Foo9668 = Foo9668.Foo Foo9667.foo
