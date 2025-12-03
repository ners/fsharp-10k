namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8069 = Foo of Foo8068 | Bar

[<RequireQualifiedAccess>]
module Foo8069 =
    let foo: Foo8069 = Foo8069.Foo Foo8068.foo
