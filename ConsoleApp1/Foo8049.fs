namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8049 = Foo of Foo8048 | Bar

[<RequireQualifiedAccess>]
module Foo8049 =
    let foo: Foo8049 = Foo8049.Foo Foo8048.foo
