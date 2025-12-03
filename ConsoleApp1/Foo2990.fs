namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2990 = Foo of Foo2989 | Bar

[<RequireQualifiedAccess>]
module Foo2990 =
    let foo: Foo2990 = Foo2990.Foo Foo2989.foo
