namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8909 = Foo of Foo8908 | Bar

[<RequireQualifiedAccess>]
module Foo8909 =
    let foo: Foo8909 = Foo8909.Foo Foo8908.foo
