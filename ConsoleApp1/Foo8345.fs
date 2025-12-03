namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8345 = Foo of Foo8344 | Bar

[<RequireQualifiedAccess>]
module Foo8345 =
    let foo: Foo8345 = Foo8345.Foo Foo8344.foo
