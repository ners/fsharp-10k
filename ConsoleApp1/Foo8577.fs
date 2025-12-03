namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8577 = Foo of Foo8576 | Bar

[<RequireQualifiedAccess>]
module Foo8577 =
    let foo: Foo8577 = Foo8577.Foo Foo8576.foo
