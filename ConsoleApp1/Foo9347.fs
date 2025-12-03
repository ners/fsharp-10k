namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9347 = Foo of Foo9346 | Bar

[<RequireQualifiedAccess>]
module Foo9347 =
    let foo: Foo9347 = Foo9347.Foo Foo9346.foo
