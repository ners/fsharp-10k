namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8526 = Foo of Foo8525 | Bar

[<RequireQualifiedAccess>]
module Foo8526 =
    let foo: Foo8526 = Foo8526.Foo Foo8525.foo
