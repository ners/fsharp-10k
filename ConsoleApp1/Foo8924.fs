namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8924 = Foo of Foo8923 | Bar

[<RequireQualifiedAccess>]
module Foo8924 =
    let foo: Foo8924 = Foo8924.Foo Foo8923.foo
