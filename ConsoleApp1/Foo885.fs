namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo885 = Foo of Foo884 | Bar

[<RequireQualifiedAccess>]
module Foo885 =
    let foo: Foo885 = Foo885.Foo Foo884.foo
