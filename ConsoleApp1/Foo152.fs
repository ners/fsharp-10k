namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo152 = Foo of Foo151 | Bar

[<RequireQualifiedAccess>]
module Foo152 =
    let foo: Foo152 = Foo152.Foo Foo151.foo
