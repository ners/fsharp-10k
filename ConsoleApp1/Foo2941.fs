namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2941 = Foo of Foo2940 | Bar

[<RequireQualifiedAccess>]
module Foo2941 =
    let foo: Foo2941 = Foo2941.Foo Foo2940.foo
