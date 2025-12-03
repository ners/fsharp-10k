namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1039 = Foo of Foo1038 | Bar

[<RequireQualifiedAccess>]
module Foo1039 =
    let foo: Foo1039 = Foo1039.Foo Foo1038.foo
