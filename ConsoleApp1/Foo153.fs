namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo153 = Foo of Foo152 | Bar

[<RequireQualifiedAccess>]
module Foo153 =
    let foo: Foo153 = Foo153.Foo Foo152.foo
