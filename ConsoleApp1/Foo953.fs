namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo953 = Foo of Foo952 | Bar

[<RequireQualifiedAccess>]
module Foo953 =
    let foo: Foo953 = Foo953.Foo Foo952.foo
