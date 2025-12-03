namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6885 = Foo of Foo6884 | Bar

[<RequireQualifiedAccess>]
module Foo6885 =
    let foo: Foo6885 = Foo6885.Foo Foo6884.foo
