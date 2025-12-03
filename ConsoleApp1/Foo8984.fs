namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8984 = Foo of Foo8983 | Bar

[<RequireQualifiedAccess>]
module Foo8984 =
    let foo: Foo8984 = Foo8984.Foo Foo8983.foo
