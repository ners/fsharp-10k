namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2416 = Foo of Foo2415 | Bar

[<RequireQualifiedAccess>]
module Foo2416 =
    let foo: Foo2416 = Foo2416.Foo Foo2415.foo
