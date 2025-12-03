namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8372 = Foo of Foo8371 | Bar

[<RequireQualifiedAccess>]
module Foo8372 =
    let foo: Foo8372 = Foo8372.Foo Foo8371.foo
