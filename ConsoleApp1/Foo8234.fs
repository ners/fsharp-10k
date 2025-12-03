namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8234 = Foo of Foo8233 | Bar

[<RequireQualifiedAccess>]
module Foo8234 =
    let foo: Foo8234 = Foo8234.Foo Foo8233.foo
