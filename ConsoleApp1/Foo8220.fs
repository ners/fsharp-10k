namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8220 = Foo of Foo8219 | Bar

[<RequireQualifiedAccess>]
module Foo8220 =
    let foo: Foo8220 = Foo8220.Foo Foo8219.foo
