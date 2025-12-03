namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2077 = Foo of Foo2076 | Bar

[<RequireQualifiedAccess>]
module Foo2077 =
    let foo: Foo2077 = Foo2077.Foo Foo2076.foo
