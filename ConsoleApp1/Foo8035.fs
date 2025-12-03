namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8035 = Foo of Foo8034 | Bar

[<RequireQualifiedAccess>]
module Foo8035 =
    let foo: Foo8035 = Foo8035.Foo Foo8034.foo
