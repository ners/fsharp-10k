namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9667 = Foo of Foo9666 | Bar

[<RequireQualifiedAccess>]
module Foo9667 =
    let foo: Foo9667 = Foo9667.Foo Foo9666.foo
