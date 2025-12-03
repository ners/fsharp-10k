namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8914 = Foo of Foo8913 | Bar

[<RequireQualifiedAccess>]
module Foo8914 =
    let foo: Foo8914 = Foo8914.Foo Foo8913.foo
