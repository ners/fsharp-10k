namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8222 = Foo of Foo8221 | Bar

[<RequireQualifiedAccess>]
module Foo8222 =
    let foo: Foo8222 = Foo8222.Foo Foo8221.foo
