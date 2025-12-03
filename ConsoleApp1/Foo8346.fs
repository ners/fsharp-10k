namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8346 = Foo of Foo8345 | Bar

[<RequireQualifiedAccess>]
module Foo8346 =
    let foo: Foo8346 = Foo8346.Foo Foo8345.foo
