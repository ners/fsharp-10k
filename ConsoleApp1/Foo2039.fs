namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2039 = Foo of Foo2038 | Bar

[<RequireQualifiedAccess>]
module Foo2039 =
    let foo: Foo2039 = Foo2039.Foo Foo2038.foo
