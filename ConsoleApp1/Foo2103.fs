namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2103 = Foo of Foo2102 | Bar

[<RequireQualifiedAccess>]
module Foo2103 =
    let foo: Foo2103 = Foo2103.Foo Foo2102.foo
