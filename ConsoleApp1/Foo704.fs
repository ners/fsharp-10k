namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo704 = Foo of Foo703 | Bar

[<RequireQualifiedAccess>]
module Foo704 =
    let foo: Foo704 = Foo704.Foo Foo703.foo
