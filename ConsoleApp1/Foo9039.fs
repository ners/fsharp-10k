namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9039 = Foo of Foo9038 | Bar

[<RequireQualifiedAccess>]
module Foo9039 =
    let foo: Foo9039 = Foo9039.Foo Foo9038.foo
