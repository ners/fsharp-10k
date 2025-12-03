namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9886 = Foo of Foo9885 | Bar

[<RequireQualifiedAccess>]
module Foo9886 =
    let foo: Foo9886 = Foo9886.Foo Foo9885.foo
