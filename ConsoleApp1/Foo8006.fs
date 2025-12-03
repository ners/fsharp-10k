namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8006 = Foo of Foo8005 | Bar

[<RequireQualifiedAccess>]
module Foo8006 =
    let foo: Foo8006 = Foo8006.Foo Foo8005.foo
