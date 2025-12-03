namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8910 = Foo of Foo8909 | Bar

[<RequireQualifiedAccess>]
module Foo8910 =
    let foo: Foo8910 = Foo8910.Foo Foo8909.foo
