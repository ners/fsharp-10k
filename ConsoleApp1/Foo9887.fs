namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9887 = Foo of Foo9886 | Bar

[<RequireQualifiedAccess>]
module Foo9887 =
    let foo: Foo9887 = Foo9887.Foo Foo9886.foo
