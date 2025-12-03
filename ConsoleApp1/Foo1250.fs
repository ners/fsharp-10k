namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1250 = Foo of Foo1249 | Bar

[<RequireQualifiedAccess>]
module Foo1250 =
    let foo: Foo1250 = Foo1250.Foo Foo1249.foo
