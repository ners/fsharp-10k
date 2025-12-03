namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6059 = Foo of Foo6058 | Bar

[<RequireQualifiedAccess>]
module Foo6059 =
    let foo: Foo6059 = Foo6059.Foo Foo6058.foo
