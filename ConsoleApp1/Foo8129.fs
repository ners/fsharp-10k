namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8129 = Foo of Foo8128 | Bar

[<RequireQualifiedAccess>]
module Foo8129 =
    let foo: Foo8129 = Foo8129.Foo Foo8128.foo
