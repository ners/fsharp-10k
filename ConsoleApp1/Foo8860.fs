namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8860 = Foo of Foo8859 | Bar

[<RequireQualifiedAccess>]
module Foo8860 =
    let foo: Foo8860 = Foo8860.Foo Foo8859.foo
